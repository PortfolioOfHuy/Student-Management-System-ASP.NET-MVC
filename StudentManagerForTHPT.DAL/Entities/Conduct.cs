using System;
using System.Collections.Generic;

namespace StudentManagerForTHPT.DAL.Entities;

public partial class Conduct
{
    public int ConductID { get; set; }

    public int StudentID { get; set; }

    public string Semester { get; set; } = null!;

    public string SchoolYear { get; set; } = null!;

    public string ConductGrade { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
