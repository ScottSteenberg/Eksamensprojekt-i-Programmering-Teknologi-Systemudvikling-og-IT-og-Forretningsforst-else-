using System;
using System.Collections.Generic;

namespace Ironmanclasslib.Models;

public partial class CoachProfile
{
    public int CoachProfileId { get; set; }

    public int CoachId { get; set; }

    public string? Name { get; set; }

    public string? Image { get; set; }

    public string? Logo { get; set; }

    public string? InfoText { get; set; }

    public virtual Coach Coach { get; set; } = null!;
}
