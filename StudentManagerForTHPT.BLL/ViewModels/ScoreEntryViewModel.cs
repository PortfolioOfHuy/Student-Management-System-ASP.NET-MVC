using System.ComponentModel.DataAnnotations;

namespace StudentManagerForTHPT.BLL.ViewModels
{
    public class ScoreEntryRow
    {
        public int StudentID { get; set; }
        public string StudentCode { get; set; } = "";
        public string FullName { get; set; } = "";
        [Range(0, 10)] public double? RegularScore { get; set; }
        [Range(0, 10)] public double? MidtermScore { get; set; }
        [Range(0, 10)] public double? FinalScore { get; set; }
        public double? SubjectAverage { get; set; }
    }

    public class ScoreEntryViewModel
    {
        public int ClassID { get; set; }
        public int SubjectID { get; set; }
        public string Semester { get; set; } = "HK1";
        public string SchoolYear { get; set; } = "2024-2025";
        public List<ScoreEntryRow> Rows { get; set; } = new();
    }
}
