using System;
using System.Collections.Generic;

namespace ExerciseProducts.Models;

public partial class CompanyInfo
{
    public int Id { get; set; }

    public string Cname { get; set; } = null!;

    public virtual ICollection<ProductInfo> ProductInfos { get; set; } = new List<ProductInfo>();
}
