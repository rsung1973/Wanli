using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class Customers
{
    public int CustomerId { get; set; }

    public Guid? ExternalId { get; set; }

    public string FirstName { get; set; } = null!;

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Reservations> Reservations { get; set; } = new List<Reservations>();
}
