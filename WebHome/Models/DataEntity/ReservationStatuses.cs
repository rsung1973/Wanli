using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class ReservationStatuses
{
    public byte ReservationStatusId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Reservations> Reservations { get; set; } = new List<Reservations>();
}
