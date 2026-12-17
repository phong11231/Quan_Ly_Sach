using System;
using System.Collections.Generic;

namespace Quan_Ly_Sach.Models;

public partial class Sach
{
    public string Ma_Sach { get; set; } = null!;

    public string? Ten_Sach { get; set; }

    public int? Nam_Xuat_Ban { get; set; }

    public int? Ma_Loai { get; set; }

    public virtual Loai_Sach? Ma_LoaiNavigation { get; set; }
}
