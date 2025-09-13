using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class SiteAmenities
{
    public int SiteAmenityId { get; set; }

    public int SiteId { get; set; }

    public int AmenityId { get; set; }

    public virtual Amenities Amenity { get; set; } = null!;

    public virtual Sites Site { get; set; } = null!;
}
