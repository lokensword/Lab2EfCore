using System;
using System.Collections.Generic;

namespace Lab2EfCore.Models;

public partial class Center
{
    public int CenterId { get; set; }

    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string? Phone { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<Master> Masters { get; set; } = new List<Master>();

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();

    public virtual ICollection<Specialization> Specializations { get; set; } = new List<Specialization>();
}
