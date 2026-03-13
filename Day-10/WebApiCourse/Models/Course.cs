using System;
using System.Collections.Generic;

namespace WebApiCourse.Models;

public partial class Course
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Tech { get; set; } = null!;

    public double? Cost { get; set; }

    public DateOnly Sdate { get; set; }
}
