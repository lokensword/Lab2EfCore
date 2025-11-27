using System;
using System.Collections.Generic;

namespace Lab2EfCore.Models;

public partial class Specialization
{
    public int SpecializationId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Master> Masters { get; set; } = new List<Master>();

    public virtual ICollection<Center> Centers { get; set; } = new List<Center>();
}
