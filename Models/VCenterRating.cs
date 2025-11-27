using System;
using System.Collections.Generic;

namespace Lab2EfCore.Models;

public partial class VCenterRating
{
    public string CenterName { get; set; } = null!;

    public int? ReviewsCount { get; set; }

    public decimal? AverageRating { get; set; }
}
