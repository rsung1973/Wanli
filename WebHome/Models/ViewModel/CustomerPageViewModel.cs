using WebHome.Models.DataEntity;

namespace WebHome.Models.ViewModel
{
    public class CustomerPageViewModel : QueryViewModel
    {
        public IEnumerable<Customers> Items { get; set; } = Enumerable.Empty<Customers>();
    }
}
