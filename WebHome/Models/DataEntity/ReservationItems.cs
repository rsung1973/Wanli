using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class ReservationItems
{
    public long ReservationItemId { get; set; }

    public long ReservationId { get; set; }

    public int? SiteId { get; set; }

    public int? SiteTypeId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public decimal PricePerNight { get; set; }

    public int? Nights { get; set; }

    public decimal? LineAmount { get; set; }

    public virtual Reservations Reservation { get; set; } = null!;

    public virtual Sites? Site { get; set; }

    public virtual SiteTypes? SiteType { get; set; }
}
