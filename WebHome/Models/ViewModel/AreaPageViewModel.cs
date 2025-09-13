using WebHome.Models.DataEntity;

namespace WebHome.Models.ViewModel
{
    public class AreaPageViewModel : QueryViewModel
    {
        public IEnumerable<Areas> Items { get; set; } = Enumerable.Empty<Areas>();
        public IEnumerable<Campgrounds> Campgrounds { get; set; } = Enumerable.Empty<Campgrounds>();
    }
}
