using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class MaintenanceRequests
{
    public long RequestId { get; set; }

    public int? SiteId { get; set; }

    public int CampgroundId { get; set; }

    public int? ReportedBy { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Campgrounds Campground { get; set; } = null!;

    public virtual Sites? Site { get; set; }
}
