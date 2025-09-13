using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class AuditLog
{
    public long AuditId { get; set; }

    public string EntityName { get; set; } = null!;

    public string? EntityId { get; set; }

    public string Action { get; set; } = null!;

    public string? Payload { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
}
