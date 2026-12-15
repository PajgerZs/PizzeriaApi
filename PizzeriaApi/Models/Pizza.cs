using System;
using System.Collections.Generic;

namespace PizzeriaApi.Models;

public partial class Pizza
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public int Price { get; set; }

    public int SizeCm { get; set; }

    public int PrepMinutes { get; set; }

    public DateTime? RegTime { get; set; }

    public Guid CategoryId { get; set; }

    public virtual Category Category { get; set; } = null!;
}
