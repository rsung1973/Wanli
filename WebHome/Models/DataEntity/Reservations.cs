using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class Reservations
{
    public long ReservationId { get; set; }

    public string ReservationNumber { get; set; } = null!;

    public int CustomerId { get; set; }

    public int CampgroundId { get; set; }

    public int? RatePlanId { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public decimal TotalAmount { get; set; }

    public string Currency { get; set; } = null!;

    public string? Notes { get; set; }

    public virtual Campgrounds Campground { get; set; } = null!;

    public virtual Customers Customer { get; set; } = null!;

    public virtual ICollection<Payments> Payments { get; set; } = new List<Payments>();

    public virtual ICollection<ReservationItems> ReservationItems { get; set; } = new List<ReservationItems>();

    public virtual ICollection<Reviews> Reviews { get; set; } = new List<Reviews>();

    public virtual ReservationStatuses StatusNavigation { get; set; } = null!;
}
