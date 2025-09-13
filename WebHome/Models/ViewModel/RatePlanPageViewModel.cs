using WebHome.Models.DataEntity;

namespace WebHome.Models.ViewModel
{
    public class RatePlanPageViewModel : QueryViewModel
    {
        public IEnumerable<RatePlans> Items { get; set; } = Enumerable.Empty<RatePlans>();
        public IEnumerable<Campgrounds> Campgrounds { get; set; } = Enumerable.Empty<Campgrounds>();
    }
}
