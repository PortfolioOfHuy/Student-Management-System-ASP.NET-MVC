using System;
using System.Collections.Generic;

namespace StudentManagerForTHPT.DAL.Entities;

public partial class Class
{
    public int ClassID { get; set; }

    public string ClassName { get; set; } = null!;

    public string GradeLevel { get; set; } = null!;

    public string? HomeroomTeacher { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
