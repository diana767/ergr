using System;
using System.Collections.Generic;

namespace WpfApp10.Models;

public partial class Proizvoditel
{
    public int IdProiz { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
