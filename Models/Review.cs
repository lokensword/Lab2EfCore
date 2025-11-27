using System;
using System.Collections.Generic;

namespace Lab2EfCore.Models;

public partial class Review
{
    public int ReviewId { get; set; }

    public int AppointmentId { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;
}
