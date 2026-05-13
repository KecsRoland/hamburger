using System;
using System.Collections.Generic;

namespace hamburger.Models;

public partial class Osszetevok
{
    public int Id { get; set; }

    public string Nev { get; set; } = null!;

    public virtual ICollection<Herkentyuburger> Herkentyuburgers { get; set; } = new List<Herkentyuburger>();
}
