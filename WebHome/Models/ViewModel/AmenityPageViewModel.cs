using WebHome.Models.DataEntity;

namespace WebHome.Models.ViewModel
{
    public class AmenityPageViewModel : QueryViewModel
    {
        public IEnumerable<Amenities> Items { get; set; } = Enumerable.Empty<Amenities>();
    }
}
