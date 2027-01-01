namespace DSharpLanguage.Runtime
{
    /// <summary>
    /// Interface of D# member that can override other
    /// </summary>
    public interface IDSharpOverridableMember : IDSharpMemberInfo
    {
        /// <summary>
        /// Member that was overriden by current
        /// </summary>
        public IDSharpOverridableMember? OverridenMember { get; }
    }
}
