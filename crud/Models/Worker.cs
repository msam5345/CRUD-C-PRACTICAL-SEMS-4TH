using System;
using System.Collections.Generic;

namespace crud.Models;

public partial class Worker
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public double? Salary { get; set; }

    public string? Post { get; set; }
}
