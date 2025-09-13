using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class RatePlans
{
    public int RatePlanId { get; set; }

    public int CampgroundId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Campgrounds Campground { get; set; } = null!;

    public virtual ICollection<Rates> Rates { get; set; } = new List<Rates>();
}
