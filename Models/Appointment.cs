using System;
using System.Collections.Generic;

namespace Lab2EfCore.Models;

public partial class Appointment
{
    public int AppointmentId { get; set; }

    public int ClientId { get; set; }

    public int CenterId { get; set; }

    public int ServiceId { get; set; }

    public int MasterId { get; set; }

    public DateOnly AppointmentDate { get; set; }

    public TimeOnly AppointmentTime { get; set; }

    public string DeviceType { get; set; } = null!;

    public string? DeviceModel { get; set; }

    public string Status { get; set; } = null!;

    public virtual Center Center { get; set; } = null!;

    public virtual Client Client { get; set; } = null!;

    public virtual Master Master { get; set; } = null!;

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual Service Service { get; set; } = null!;
}
