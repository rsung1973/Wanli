using WebHome.Models.DataEntity;

namespace WebHome.Models.ViewModel
{
    public class SiteAmenityPageViewModel : QueryViewModel
    {
        public IEnumerable<SiteAmenities> Items { get; set; } = Enumerable.Empty<SiteAmenities>();
        public IEnumerable<Sites> Sites { get; set; } = Enumerable.Empty<Sites>();
        public IEnumerable<Amenities> Amenities { get; set; } = Enumerable.Empty<Amenities>();
    }
}
