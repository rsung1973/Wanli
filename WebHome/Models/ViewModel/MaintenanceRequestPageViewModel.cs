using WebHome.Models.DataEntity;

namespace WebHome.Models.ViewModel
{
    public class MaintenanceRequestPageViewModel : QueryViewModel
    {
        public IEnumerable<MaintenanceRequests> Items { get; set; } = Enumerable.Empty<MaintenanceRequests>();
        public IEnumerable<Campgrounds> Campgrounds { get; set; } = Enumerable.Empty<Campgrounds>();
        public IEnumerable<Sites> Sites { get; set; } = Enumerable.Empty<Sites>();
        public IEnumerable<string> StatusOptions { get; set; } = Enumerable.Empty<string>();
    }
}
