using WebHome.Models.DataEntity;

namespace WebHome.Models.ViewModel
{
    public class SiteTypePageViewModel : QueryViewModel
    {
        public IEnumerable<SiteTypes> Items { get; set; } = Enumerable.Empty<SiteTypes>();
    }
}
