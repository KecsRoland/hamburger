using System;
using System.Collections.Generic;

namespace hamburger.Models;

public partial class Herkentyuburger
{
    public int Id { get; set; }

    public int HamburgerId { get; set; }

    public int OsszetevoId { get; set; }

    public double Mennyiseg { get; set; }

    public string MennyisegiEgyseg { get; set; } = null!;

    public virtual Hamburger Hamburger { get; set; } = null!;

    public virtual Osszetevok Osszetevo { get; set; } = null!;
}
