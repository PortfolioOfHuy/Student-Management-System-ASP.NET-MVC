using System;
using System.Collections.Generic;

namespace StudentManagerForTHPT.DAL.Entities;

public partial class Score
{
    public int ScoreID { get; set; }

    public int StudentID { get; set; }

    public int SubjectID { get; set; }

    public double? RegularScore { get; set; }

    public double? MidtermScore { get; set; }

    public double? FinalScore { get; set; }

    public string Semester { get; set; } = null!;

    public string SchoolYear { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;

    public virtual Subject Subject { get; set; } = null!;
}
