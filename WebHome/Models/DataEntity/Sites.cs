using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class Sites
{
    public int SiteId { get; set; }

    public int CampgroundId { get; set; }

    public int? AreaId { get; set; }

    public string SiteNumber { get; set; } = null!;

    public int SiteTypeId { get; set; }

    public bool IsAccessible { get; set; }

    public int? MaxRvLength { get; set; }

    public bool HasElectricity { get; set; }

    public bool HasWater { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Areas? Area { get; set; }

    public virtual Campgrounds Campground { get; set; } = null!;

    public virtual ICollection<MaintenanceRequests> MaintenanceRequests { get; set; } = new List<MaintenanceRequests>();

    public virtual ICollection<ReservationItems> ReservationItems { get; set; } = new List<ReservationItems>();

    public virtual ICollection<Reviews> Reviews { get; set; } = new List<Reviews>();

    public virtual ICollection<SiteAmenities> SiteAmenities { get; set; } = new List<SiteAmenities>();

    public virtual ICollection<SiteBlocks> SiteBlocks { get; set; } = new List<SiteBlocks>();

    public virtual ICollection<SitePhotos> SitePhotos { get; set; } = new List<SitePhotos>();

    public virtual SiteTypes SiteType { get; set; } = null!;
}
