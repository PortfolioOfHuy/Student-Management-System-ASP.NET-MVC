using System;
using System.Collections.Generic;

namespace StudentManagerForTHPT.DAL.Entities;

public partial class Student
{
    public int StudentID { get; set; }

    public string StudentCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Gender { get; set; } = null!;

    public DateOnly BirthDate { get; set; }

    public string? Address { get; set; }

    public string? Ethnicity { get; set; }

    public string? Phone { get; set; }

    public int ClassID { get; set; }

    public virtual Class Class { get; set; }

    public virtual ICollection<Conduct> Conducts { get; set; } = new List<Conduct>();

    public virtual ICollection<Score> Scores { get; set; } = new List<Score>();
}
