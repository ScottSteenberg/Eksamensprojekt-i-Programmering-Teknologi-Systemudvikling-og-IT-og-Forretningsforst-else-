using System;
using System.Collections.Generic;

namespace Ironmanclasslib.Models;

public partial class Coach
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? Age { get; set; }

    public string? LocationArea { get; set; }

    public string? UserId { get; set; }

    public virtual ICollection<CoachProfile> CoachProfiles { get; set; } = new List<CoachProfile>();
}
