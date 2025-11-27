using System;
using System.Collections.Generic;

namespace Lab2EfCore.Models;

public partial class WorkSchedule
{
    public int ScheduleId { get; set; }

    public int MasterId { get; set; }

    public DateOnly WorkDate { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public virtual Master Master { get; set; } = null!;
}
