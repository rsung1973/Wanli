using WebHome.Models.DataEntity;

namespace WebHome.Models.ViewModel
{
    public class ReviewPageViewModel : QueryViewModel
    {
        public IEnumerable<Reviews> Items { get; set; } = Enumerable.Empty<Reviews>();
        public IEnumerable<Reservations> Reservations { get; set; } = Enumerable.Empty<Reservations>();
        public IEnumerable<Sites> Sites { get; set; } = Enumerable.Empty<Sites>();
    }
}
