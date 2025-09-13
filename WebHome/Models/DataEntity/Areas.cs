using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class Areas
{
    public int AreaId { get; set; }

    public int CampgroundId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int? SortOrder { get; set; }

    public virtual Campgrounds Campground { get; set; } = null!;

    public virtual ICollection<Sites> Sites { get; set; } = new List<Sites>();
}
