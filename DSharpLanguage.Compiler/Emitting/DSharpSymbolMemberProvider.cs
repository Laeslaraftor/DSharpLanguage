using DSharpLanguage.Compiler.Builders;
using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Runtime;
using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Emitting
{
    /// <summary>
    /// Maps symbols to builders. Created once per compilation emit pass
    /// </summary>
    public sealed class DSharpSymbolMemberProvider(DSharpAssemblyBuilder assembly) : IDSharpSymbolMemberProvider
    {
        private readonly Dictionary<DSharpTypeSymbol, IDSharpType> _types = [];
        private readonly Dictionary<DSharpSymbol, IDSharpMemberInfo> _members = [];
        private readonly Dictionary<DSharpSymbol, DSharpMethodBuilderParameter> _locals = [];

        #region Controls
        public IDSharpType GetType(DSharpTypeSymbol type)
        {
            if (_types.TryGetValue(type, out var result))
            {
                return result;
            }
            result = type switch
            {
                DSharpPointerTypeSymbol pointer => assembly.CreatePointer(GetType(pointer.PointeeType)),
                DSharpNamedTypeSymbol named => GetOrCreateTypeBuilder(named),
                DSharpArrayTypeSymbol array => assembly.CreateArray(GetType(array.ElementType)),
                DSharpTypeParameterSymbol typeParam => GetOrCreateTypeParameter(typeParam),
                _ => throw new ArgumentException($"Unsupported type symbol: {type}")
            };
            _types.Add(type, result);
            return result;
        }

        public IDSharpMemberInfo GetMember(DSharpSymbol symbol) => symbol switch
        {
            DSharpMethodSymbol method => GetMethod(method),
            DSharpFieldSymbol field => GetField(field),
            DSharpPropertySymbol property => GetProperty(property),
            DSharpEventSymbol @event => GetEvent(@event),
            DSharpNamedTypeSymbol type => GetType(type),
            _ => throw new ArgumentException($"Unsupported member symbol: {symbol}")
        };

        public IDSharpMethodInfo GetMethod(DSharpMethodSymbol method)
        {
            if (_members.TryGetValue(method, out var result))
            {
                return (IDSharpMethodInfo)result;
            }
            var declaringType = method.ContainingTypeSymbol;
            DSharpMethodBuilder builder;
            if (declaringType != null)
            {
                var typeBuilder = (DSharpTypeBuilder)GetType(declaringType);
                builder = method.MethodKind switch
                {
                    DSharpMethodKind.Constructor or DSharpMethodKind.StaticConstructor => typeBuilder.CreateConstructor(method.IsStatic),
                    DSharpMethodKind.Destructor => typeBuilder.CreateFinalizer(),
                    _ => typeBuilder.CreateMethod(method.Name)
                };
            }
            else
            {
                builder = assembly.CreateGlobalFunction(method.Name);
            }
            SetupMethodBuilder(builder, method);
            _members.Add(method, builder);
            return builder;
        }

        public IDSharpFieldInfo GetField(DSharpFieldSymbol field)
        {
            if (_members.TryGetValue(field, out var result))
            {
                return (IDSharpFieldInfo)result;
            }
            var declaringType = (DSharpTypeBuilder)GetType(field.ContainingTypeSymbol);
            var builder = declaringType.CreateField(field.Name);
            builder.Access = ConvertAccess(field.DeclaredAccessibility);
            builder.IsStatic = field.IsStatic;
            builder.IsReadOnly = field.IsReadOnly;
            builder.FieldTypeResolver = () => assembly.GetTypeToken(GetType(field.Type));
            _members.Add(field, builder);
            return builder;
        }

        public IDSharpPropertyInfo GetProperty(DSharpPropertySymbol property)
        {
            if (_members.TryGetValue(property, out var result))
            {
                return (IDSharpPropertyInfo)result;
            }
            var declaringType = (DSharpTypeBuilder)GetType(property.ContainingTypeSymbol);
            var builder = property.IsIndexer ? declaringType.CreateIndexer() : declaringType.CreateProperty(property.Name);
            builder.Access = ConvertAccess(property.DeclaredAccessibility);
            builder.IsStatic = property.IsStatic;
            builder.IsVirtual = property.IsVirtual;
            builder.IsAbstract = property.IsAbstract;
            builder.IsSealed = property.IsSealed;
            builder.PropertyTypeResolver = () => assembly.GetTypeToken(GetType(property.Type));

            if (property.IsIndexer)
            {
                var indexer = (DSharpIndexerBuilder)builder;

                foreach (var parameter in property.Parameters)
                {
                    indexer.Parameters.Add(new(indexer.Assembly)
                    {
                        Name = parameter.Name,
                        Mode = parameter.RefKind.ToParameterMode(),
                        TypeGetter = () => indexer.Assembly.GetTypeToken(GetType(parameter.Type))
                    });
                }
            }

            _members.Add(property, builder);
            return builder;
        }

        public IDSharpEventInfo GetEvent(DSharpEventSymbol @event)
        {
            if (_members.TryGetValue(@event, out var result))
            {
                return (IDSharpEventInfo)result;
            }
            var declaringType = (DSharpTypeBuilder)GetType(@event.ContainingTypeSymbol);
            var builder = declaringType.CreateEvent(@event.Name);
            builder.Access = ConvertAccess(@event.DeclaredAccessibility);
            builder.IsStatic = @event.IsStatic;
            builder.EventTypeResolver = () => assembly.GetTypeToken(GetType(@event.Type));
            _members.Add(@event, builder);
            return builder;
        }

        public IDSharpParameterInfo GetParameter(DSharpParameterSymbol parameter)
        {
            if (_locals.TryGetValue(parameter, out var result))
            {
                return result;
            }
            var paramBuilder = new DSharpMethodBuilderParameter(assembly)
            {
                Name = parameter.Name,
                Mode = ConvertRefKind(parameter.RefKind),
                TypeGetter = () => assembly.GetTypeToken(GetType(parameter.Type))
            };
            _locals.Add(parameter, paramBuilder);
            return paramBuilder;
        }

        public IDSharpParameterInfo GetOrCreateLocal(DSharpLocalSymbol local)
        {
            if (_locals.TryGetValue(local, out var result))
            {
                return result;
            }
            result = new DSharpMethodBuilderParameter(assembly)
            {
                Name = local.Name,
                TypeGetter = () => assembly.GetTypeToken(GetType(local.Type))
            };
            _locals.Add(local, result);
            return result;
        }
        #endregion

        #region Extra
        private IDSharpType GetOrCreateTypeBuilder(DSharpNamedTypeSymbol type)
        {
            var metadataName = type.Key.MetadataName;
            if (assembly.TryGetType(metadataName, out var existing))
            {
                return existing;
            }
            var builder = assembly.CreateType(type.Name);
            builder.Access = ConvertAccess(type.DeclaredAccessibility);
            builder.ObjectType = ConvertObjectType(type.TypeKind);
            builder.IsStatic = type.IsStatic;
            builder.IsAbstract = type.IsAbstract;
            builder.IsSealed = type.IsSealed;
            builder.Namespace = type.Key.Namespace.Length > 0 ? type.Key.Namespace : null;
            return builder;
        }

        private IDSharpType GetOrCreateTypeParameter(DSharpTypeParameterSymbol typeParam)
        {
            if (typeParam.Owner is DSharpNamedTypeSymbol ownerType)
            {
                var ownerBuilder = (DSharpTypeBuilder)GetType(ownerType);
                return ownerBuilder.CreateGenericType(typeParam.Name);
            }
            throw new ArgumentException($"Unable to create type parameter without owner");
        }

        private void SetupMethodBuilder(DSharpMethodBuilder builder, DSharpMethodSymbol method)
        {
            builder.Access = ConvertAccess(method.DeclaredAccessibility);
            builder.IsStatic = method.IsStatic;
            builder.IsVirtual = method.IsVirtual;
            builder.IsAbstract = method.IsAbstract;
            builder.IsSealed = method.IsSealed;
            builder.IsExtern = method.IsExtern;
            builder.ReturnTypeResolver = method.ReturnType == null ? null : () => assembly.GetTypeToken(GetType(method.ReturnType));
            foreach (var parameter in method.Parameters)
            {
                builder.Parameters.Add(new(assembly)
                {
                    Name = parameter.Name,
                    Mode = ConvertRefKind(parameter.RefKind),
                    TypeGetter = () => assembly.GetTypeToken(GetType(parameter.Type))
                });
            }
        }

        private static DSharpAccessModifier ConvertAccess(DSharpAccessibility accessibility) => accessibility switch
        {
            DSharpAccessibility.Public => DSharpAccessModifier.Public,
            DSharpAccessibility.Private => DSharpAccessModifier.Private,
            DSharpAccessibility.Protected => DSharpAccessModifier.Protected,
            DSharpAccessibility.Internal => DSharpAccessModifier.Internal,
            DSharpAccessibility.ProtectedOrInternal => DSharpAccessModifier.Protected,
            DSharpAccessibility.ProtectedAndInternal => DSharpAccessModifier.Private,
            _ => DSharpAccessModifier.Private
        };

        private static DSharpObjectType ConvertObjectType(DSharpTypeKind kind) => kind switch
        {
            DSharpTypeKind.Class => DSharpObjectType.Class,
            DSharpTypeKind.Struct => DSharpObjectType.Struct,
            DSharpTypeKind.Interface => DSharpObjectType.Interface,
            DSharpTypeKind.Enum => DSharpObjectType.Enum,
            DSharpTypeKind.Delegate => DSharpObjectType.Delegate,
            _ => DSharpObjectType.Class
        };

        private static DSharpMethodParameterMode ConvertRefKind(DSharpRefKind kind) => kind switch
        {
            DSharpRefKind.Ref => DSharpMethodParameterMode.Ref,
            DSharpRefKind.Out => DSharpMethodParameterMode.Out,
            DSharpRefKind.This => DSharpMethodParameterMode.This,
            DSharpRefKind.Params => DSharpMethodParameterMode.Params,
            _ => DSharpMethodParameterMode.Default
        };
        #endregion
    }
}
