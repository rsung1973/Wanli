using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class Reviews
{
    public long ReviewId { get; set; }

    public long? ReservationId { get; set; }

    public int? SiteId { get; set; }

    public int? CustomerId { get; set; }

    public byte Rating { get; set; }

    public string? Title { get; set; }

    public string? Body { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Campgrounds? Customer { get; set; }

    public virtual Reservations? Reservation { get; set; }

    public virtual Sites? Site { get; set; }
}
