using WebHome.Models.DataEntity;

namespace WebHome.Models.ViewModel
{
    public class CampgroundPageViewModel : QueryViewModel
    {
        public IEnumerable<Campgrounds> Items { get; set; } = Enumerable.Empty<Campgrounds>();
    }

    public class QueryViewModel
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public string? Q { get; set; }
        public bool ShowAll => PageSize <= 0;
        public int StartItem => TotalCount == 0 ? 0 : (ShowAll ? 1 : (PageIndex - 1) * PageSize + 1);
        public int EndItem => TotalCount == 0 ? 0 : (ShowAll ? TotalCount : Math.Min(PageIndex * PageSize, TotalCount));
        // Base URL for AJAX pagination / querying, without query string
        public string? FetchUrl { get; set; } = "/CampGround/Index";
    }
}
