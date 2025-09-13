using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class Rates
{
    public int RateId { get; set; }

    public int RatePlanId { get; set; }

    public int? SiteTypeId { get; set; }

    public DateOnly FromDate { get; set; }

    public DateOnly ToDate { get; set; }

    public decimal PricePerNight { get; set; }

    public int? MinNights { get; set; }

    public int? MaxNights { get; set; }

    public virtual RatePlans RatePlan { get; set; } = null!;

    public virtual SiteTypes? SiteType { get; set; }
}
