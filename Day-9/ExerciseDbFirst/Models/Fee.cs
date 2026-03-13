using System;
using System.Collections.Generic;

namespace ExerciseDbFirst.Models;

public partial class Fee
{
    public int Tid { get; set; }

    public int? Sid { get; set; }

    public double? Sfee { get; set; }

    public DateOnly? PaymentDate { get; set; }

    public virtual Student? SidNavigation { get; set; }
}
