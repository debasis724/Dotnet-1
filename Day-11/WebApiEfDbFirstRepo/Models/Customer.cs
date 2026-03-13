using System;
using System.Collections.Generic;

namespace WebApiEfDbFirstRepo.Models;

public partial class Customer
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Contact { get; set; } = null!;

    public string City { get; set; } = null!;
}
