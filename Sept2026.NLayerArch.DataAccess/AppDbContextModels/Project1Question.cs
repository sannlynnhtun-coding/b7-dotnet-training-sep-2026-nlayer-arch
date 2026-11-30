using System;
using System.Collections.Generic;

namespace Sept2026.NLayerArch.DataAccess.AppDbContextModels;

public partial class Project1Question
{
    public int QuestionId { get; set; }

    public int QuestionNo { get; set; }

    public string QuestionName { get; set; } = null!;

    public virtual ICollection<Project1Answer> Project1Answers { get; set; } = new List<Project1Answer>();
}
