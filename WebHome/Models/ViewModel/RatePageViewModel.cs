using WebHome.Models.DataEntity;

namespace WebHome.Models.ViewModel
{
    public class RatePageViewModel : QueryViewModel
    {
        public IEnumerable<Rates> Items { get; set; } = Enumerable.Empty<Rates>();
        public IEnumerable<RatePlans> RatePlans { get; set; } = Enumerable.Empty<RatePlans>();
        public IEnumerable<SiteTypes> SiteTypes { get; set; } = Enumerable.Empty<SiteTypes>();
    }
}
