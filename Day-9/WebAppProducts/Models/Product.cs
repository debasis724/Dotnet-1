using System;
using System.Collections.Generic;

namespace WebAppProducts.Models;

public partial class Product
{
    public int Pid { get; set; }

    public string Pname { get; set; } = null!;

    public double? Pprice { get; set; }

    public int? Pcategory { get; set; }

    public virtual Category? PcategoryNavigation { get; set; }
}
