using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class SiteTypes
{
    public int SiteTypeId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int? MaxOccupancy { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Rates> Rates { get; set; } = new List<Rates>();

    public virtual ICollection<ReservationItems> ReservationItems { get; set; } = new List<ReservationItems>();

    public virtual ICollection<Sites> Sites { get; set; } = new List<Sites>();
}
