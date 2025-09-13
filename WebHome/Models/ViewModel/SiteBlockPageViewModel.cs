using WebHome.Models.DataEntity;

namespace WebHome.Models.ViewModel
{
    public class SiteBlockPageViewModel : QueryViewModel
    {
        public IEnumerable<SiteBlocks> Items { get; set; } = Enumerable.Empty<SiteBlocks>();
        public IEnumerable<Sites> Sites { get; set; } = Enumerable.Empty<Sites>();
        public IEnumerable<string> BlockTypeOptions { get; set; } = Enumerable.Empty<string>();
    }
}
