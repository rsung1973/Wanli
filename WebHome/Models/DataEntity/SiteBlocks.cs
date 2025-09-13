using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class SiteBlocks
{
    public long SiteBlockId { get; set; }

    public int SiteId { get; set; }

    public string BlockType { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public string? Reason { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Sites Site { get; set; } = null!;
}
