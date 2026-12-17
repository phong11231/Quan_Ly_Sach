using System;
using System.Collections.Generic;

namespace Quan_Ly_Sach.Models;

public partial class Loai_Sach
{
    public int Ma_Loai { get; set; }

    public string? Ten_Loai { get; set; }

    public virtual ICollection<Sach> Saches { get; set; } = new List<Sach>();
}
