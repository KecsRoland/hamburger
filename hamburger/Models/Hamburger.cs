using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace hamburger.Models;

public partial class Hamburger
{
    public int Id { get; set; }

    public string Nev { get; set; } = null!;

    public double Ar { get; set; }

    public int HusegPont { get; set; }

    [JsonIgnore]
    public virtual ICollection<Herkentyuburger> Herkentyuburgers { get; set; } = new List<Herkentyuburger>();
}
