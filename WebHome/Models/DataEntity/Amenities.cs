using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class Amenities
{
    public int AmenityId { get; set; }

    public string? Code { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<SiteAmenities> SiteAmenities { get; set; } = new List<SiteAmenities>();
}
