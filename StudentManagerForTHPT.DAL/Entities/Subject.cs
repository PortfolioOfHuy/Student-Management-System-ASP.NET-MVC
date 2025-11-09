using System;
using System.Collections.Generic;

namespace StudentManagerForTHPT.DAL.Entities;

public partial class Subject
{
    public int SubjectID { get; set; }

    public string SubjectName { get; set; } = null!;

    public int? Coefficient { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Score> Scores { get; set; } = new List<Score>();
}
