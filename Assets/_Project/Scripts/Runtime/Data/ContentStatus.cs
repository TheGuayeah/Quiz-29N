namespace Quiz29N.Data
{
    /// <summary>Editorial status of a proposal or promise. Only <see cref="Verified"/> entries reach players.</summary>
    public static class ContentStatus
    {
        public const string Draft = "draft";
        public const string Reviewed = "reviewed";
        public const string Verified = "verified";
    }
}
