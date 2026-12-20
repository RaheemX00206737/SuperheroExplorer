namespace SuperheroExplorer.Helpers
{
    public static class DisplayHelper
    {
        public const string OtherPublisher = "Other / unknown";
        //theres some wrong publisher names
        // fixing publisher list so only these values are treated as real publishers.
        private static readonly HashSet<string> KnownPublishers = new(StringComparer.OrdinalIgnoreCase)
        {
            "ABC Studios", "Dark Horse Comics", "DC Comics", "George Lucas", "Icon Comics",
            "IDW Publishing", "Image Comics", "J. K. Rowling", "J. R. R. Tolkien", "Marvel Comics",
            "Microsoft", "NBC - Heroes", "Rebellion", "Shueisha", "Sony Pictures", "South Park",
            "Star Trek", "SyFy", "Titan Books", "Universal Studios", "Wildstorm"
        };

        public static bool IsMissing(string? value) =>
            string.IsNullOrWhiteSpace(value) || value.Trim() == "-";

        public static string OrUnknown(string? value) =>
            IsMissing(value) ? "Unknown" : value!;

        public static string Publisher(string? publisher) =>
            !IsMissing(publisher) && KnownPublishers.Contains(publisher!.Trim())
                ? publisher.Trim()
                : OtherPublisher;
    }
}
