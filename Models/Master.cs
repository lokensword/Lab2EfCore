using System;
using System.Collections.Generic;

namespace Lab2EfCore.Models;

public partial class Master
{
    public int MasterId { get; set; }

    public int CenterId { get; set; }

    public string FullName { get; set; } = null!;

    public int? SpecializationId { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Center Center { get; set; } = null!;

    public virtual Specialization? Specialization { get; set; }

    public virtual ICollection<WorkSchedule> WorkSchedules { get; set; } = new List<WorkSchedule>();
}
