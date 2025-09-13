using System;
using System.Collections.Generic;

namespace WebHome.Models.DataEntity;

public partial class SitePhotos
{
    public int PhotoId { get; set; }

    public int SiteId { get; set; }

    public string Url { get; set; } = null!;

    public string? Caption { get; set; }

    public int? SortOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Sites Site { get; set; } = null!;
}
