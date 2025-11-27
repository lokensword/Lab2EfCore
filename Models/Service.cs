using System;
using System.Collections.Generic;

namespace Lab2EfCore.Models;

public partial class Service
{
    public int ServiceId { get; set; }

    public int CenterId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int DurationMinutes { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Center Center { get; set; } = null!;
}
