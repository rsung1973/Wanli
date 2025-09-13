using WebHome.Models.DataEntity;

namespace WebHome.Models.ViewModel
{
    public class ReservationPageViewModel : QueryViewModel
    {
        public IEnumerable<Reservations> Items { get; set; } = Enumerable.Empty<Reservations>();
        public IEnumerable<Campgrounds> Campgrounds { get; set; } = Enumerable.Empty<Campgrounds>();
        public IEnumerable<Customers> Customers { get; set; } = Enumerable.Empty<Customers>();
        public IEnumerable<ReservationStatuses> Statuses { get; set; } = Enumerable.Empty<ReservationStatuses>();
    }
}
