using System;
using System.Collections.Generic;

namespace Sept2026.NLayerArch.DataAccess.AppDbContextModels;

public partial class Grade
{
    public int GradeId { get; set; }

    public int StudentId { get; set; }

    public string Subject { get; set; } = null!;

    public int Mark { get; set; }

    public virtual Student Student { get; set; } = null!;
}
