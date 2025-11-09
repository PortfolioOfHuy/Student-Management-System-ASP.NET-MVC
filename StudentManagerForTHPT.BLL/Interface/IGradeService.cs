namespace StudentManagerForTHPT.BLL.Interface
{
    public interface IGradeService
    {
        double? CalcSubjectAverage(double? regular, double? midterm, double? final,
                                   double regularW = 0.2, double midtermW = 0.3, double finalW = 0.5);
        Task<double?> CalcSemesterAverageAsync(int studentId, string semester, string schoolYear);
        Task<(double? Average, string AcademicRank, bool Promoted)> EvaluateAsync(
            int studentId, string semester, string schoolYear);
    }
}
