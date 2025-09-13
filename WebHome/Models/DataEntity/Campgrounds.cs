using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class Campgrounds
{
    public int CampgroundId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? TimeZone { get; set; }

    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Areas> Areas { get; set; } = new List<Areas>();

    public virtual ICollection<MaintenanceRequests> MaintenanceRequests { get; set; } = new List<MaintenanceRequests>();

    public virtual ICollection<RatePlans> RatePlans { get; set; } = new List<RatePlans>();

    public virtual ICollection<Reservations> Reservations { get; set; } = new List<Reservations>();

    public virtual ICollection<Reviews> Reviews { get; set; } = new List<Reviews>();

    public virtual ICollection<Sites> Sites { get; set; } = new List<Sites>();
}
