using System;
using System.Collections.Generic;

namespace WebApiAzure.Models;

public partial class Emp
{
    public int Id { get; set; }

    public string Fname { get; set; } = null!;

    public string Lname { get; set; } = null!;

    public double? Salary { get; set; }
}
