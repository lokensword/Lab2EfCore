using System;
using System.Collections.Generic;

namespace Lab2EfCore.Models;

public partial class VAppointmentDetail
{
    public int AppointmentId { get; set; }

    public DateOnly AppointmentDate { get; set; }

    public string Status { get; set; } = null!;

    public string ClientName { get; set; } = null!;

    public string? ClientPhone { get; set; }

    public string CarBrand { get; set; } = null!;

    public string? CarModel { get; set; }

    public string CenterName { get; set; } = null!;

    public string ServiceName { get; set; } = null!;

    public decimal Price { get; set; }

    public string MasterName { get; set; } = null!;
}
