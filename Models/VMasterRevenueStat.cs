using System;
using System.Collections.Generic;

namespace Lab2EfCore.Models;

public partial class VMasterRevenueStat
{
    public string MasterName { get; set; } = null!;

    public string CenterName { get; set; } = null!;

    public int? TotalOrders { get; set; }

    public decimal? TotalRevenue { get; set; }
}
