using WebHome.Models.DataEntity;

namespace WebHome.Models.ViewModel
{
    public class SitePageViewModel : QueryViewModel
    {
        public IEnumerable<Sites> Items { get; set; } = Enumerable.Empty<Sites>();
        public IEnumerable<Campgrounds> Campgrounds { get; set; } = Enumerable.Empty<Campgrounds>();
        public IEnumerable<Areas> Areas { get; set; } = Enumerable.Empty<Areas>();
        public IEnumerable<SiteTypes> SiteTypes { get; set; } = Enumerable.Empty<SiteTypes>();
        public int? CampgroundId { get; set; }
    }
}
