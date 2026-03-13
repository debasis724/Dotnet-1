using System;
using System.Collections.Generic;

namespace ExerciseDbFirst.Models;

public partial class Student
{
    public int Sid { get; set; }

    public string? Sname { get; set; }

    public string? Semail { get; set; }

    public string? Scontact { get; set; }

    public virtual ICollection<Fee> Fees { get; set; } = new List<Fee>();
}
