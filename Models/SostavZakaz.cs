using System;
using System.Collections.Generic;

namespace WpfApp10.Models;

public partial class SostavZakaz
{
    public int IdSostav { get; set; }

    public int IdTovar { get; set; }

    public int IdZakaz { get; set; }

    public int Kol { get; set; }

    public virtual Tovar IdTovarNavigation { get; set; } = null!;

    public virtual Zakaz IdZakazNavigation { get; set; } = null!;
}
