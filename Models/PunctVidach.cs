using System;
using System.Collections.Generic;

namespace WpfApp10.Models;

public partial class PunctVidach
{
    public int IdPuncta { get; set; }

    public int Number { get; set; }

    public string Adres { get; set; } = null!;

    public virtual ICollection<Zakaz> Zakazs { get; set; } = new List<Zakaz>();
}
