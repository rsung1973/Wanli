using WebHome.Models.DataEntity;

namespace WebHome.Models.ViewModel
{
    public class PaymentPageViewModel : QueryViewModel
    {
        public IEnumerable<Payments> Items { get; set; } = Enumerable.Empty<Payments>();
        public IEnumerable<Reservations> Reservations { get; set; } = Enumerable.Empty<Reservations>();
        public IEnumerable<string> StatusOptions { get; set; } = Enumerable.Empty<string>();
        public IEnumerable<string> Methods { get; set; } = Enumerable.Empty<string>();
    }
}
