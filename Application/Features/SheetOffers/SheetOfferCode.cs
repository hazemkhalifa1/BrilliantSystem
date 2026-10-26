using System.Text.RegularExpressions;

namespace BrilliantSystem.Application.Features.SheetOffers
{
    /// <summary>
    /// Builds the offer code: BE-QI-{YY}-{ProjectNum}-Rev{NN}
    /// where YY is the offer year, ProjectNum comes from the project and
    /// NN is the revision, incremented on every edit.
    /// </summary>
    public static class SheetOfferCode
    {
        public const string Prefix = "BE-QI";

        private static readonly Regex RevisionPattern =
            new(@"-Rev(\d+)\s*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static string Build(int year, int projectNum, int revision)
        {
            var yy = ((year % 100) + 100) % 100;
            var number = projectNum > 0 ? projectNum.ToString() : "000";
            return $"{Prefix}-{yy:00}-{number}-Rev{revision:00}";
        }

        /// <summary>Revision stored in an existing code, or -1 when it does not follow the pattern.</summary>
        public static int RevisionOf(string? code)
        {
            if (string.IsNullOrWhiteSpace(code)) return -1;

            var match = RevisionPattern.Match(code.Trim());
            return match.Success && int.TryParse(match.Groups[1].Value, out var revision)
                ? revision
                : -1;
        }

        /// <summary>Code of a brand new offer (Rev00).</summary>
        public static string First(int year, int projectNum) => Build(year, projectNum, 0);

        /// <summary>Code of an edited offer: same year/project, revision + 1.</summary>
        public static string Next(string? previousCode, int year, int projectNum)
        {
            var previous = RevisionOf(previousCode);
            return Build(year, projectNum, previous < 0 ? 0 : previous + 1);
        }
    }
}
