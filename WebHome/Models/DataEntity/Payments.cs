using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class Payments
{
    public long PaymentId { get; set; }

    public long ReservationId { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = null!;

    public string? PaymentMethod { get; set; }

    public string? ProviderReference { get; set; }

    public DateTime? PaidAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Status { get; set; } = null!;

    public virtual Reservations Reservation { get; set; } = null!;
}
