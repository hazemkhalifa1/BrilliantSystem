namespace BrilliantSystem.Application.Features.SheetOffers.Dtos
{
    /// <summary>
    /// One offer plus all of its older revisions, newest revision first.
    /// The list groups the offers of the same project so that the latest
    /// revision is shown and the older ones can be collapsed under it.
    /// </summary>
    public class SheetOfferFamilyDto
    {
        /// <summary>Grouping key (the project, or the code when the offer has no project).</summary>
        public string Key { get; set; } = string.Empty;

        public Guid ProjectId { get; set; }

        /// <summary>Newest revision first: <c>[0]</c> is always the current offer.</summary>
        public List<SheetOfferListItemDto> Revisions { get; set; } = new();

        /// <summary>Code of the current (newest) offer.</summary>
        public string Code => Revisions.Count > 0 ? Revisions[0].Code : string.Empty;

        public int RevisionCount => Revisions.Count;
    }

    /// <summary>One page of offer groups.</summary>
    public class SheetOfferFamilyPageDto
    {
        public IReadOnlyList<SheetOfferFamilyDto> Items { get; init; } = [];
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 20;

        /// <summary>Number of groups (projects/codes) — this is what the pager counts.</summary>
        public int TotalFamilies { get; init; }

        /// <summary>Number of offers including every older revision.</summary>
        public int TotalOffers { get; init; }

        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalFamilies / (double)PageSize) : 0;
    }
}
