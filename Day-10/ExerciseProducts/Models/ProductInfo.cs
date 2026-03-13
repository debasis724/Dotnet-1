using System;
using System.Collections.Generic;

namespace ExerciseProducts.Models;

public partial class ProductInfo
{
    public int Pid { get; set; }

    public string Pname { get; set; } = null!;

    public double? Pprice { get; set; }

    public DateOnly? Pmdate { get; set; }

    public int? Id { get; set; }

    public virtual CompanyInfo? IdNavigation { get; set; }
}
