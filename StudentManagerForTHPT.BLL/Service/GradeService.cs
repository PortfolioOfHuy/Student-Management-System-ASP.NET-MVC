using Microsoft.EntityFrameworkCore;
using StudentManagerForTHPT.BLL.Interface;
using StudentManagerForTHPT.DAL.Data;

public class GradeService : IGradeService
{
    private readonly AppDbContext _db;
    public GradeService(AppDbContext db) => _db = db;

    public double? CalcSubjectAverage(double? r, double? m, double? f,
                                      double rw = 0.2, double mw = 0.3, double fw = 0.5)
        => (r is null || m is null || f is null) ? null
                                                 : Math.Round(rw * r.Value + mw * m.Value + fw * f.Value, 2);

    public async Task<double?> CalcSemesterAverageAsync(int studentId, string semester, string schoolYear)
    {
        var scores = await _db.Scores
            .Include(s => s.Subject)
            .Where(s => s.StudentID == studentId
                     && s.Semester == semester
                     && s.SchoolYear == schoolYear)
            .ToListAsync();

        var items = scores
            .Select(s => new
            {
                Coef = s.Subject?.Coefficient ?? 1, // nếu null thì mặc định 1
                Avg = CalcSubjectAverage(s.RegularScore, s.MidtermScore, s.FinalScore) // double?
            })
            .Where(x => x.Avg.HasValue && x.Coef > 0)
            .ToList();

        if (!items.Any()) return null;

        double sum = items.Sum(x => x.Avg!.Value * x.Coef);
        int coef = items.Sum(x => x.Coef);

        if (coef == 0) return null;
        return Math.Round(sum / (double)coef, 2);
    }

    public async Task<(double? Average, string AcademicRank, bool Promoted)> EvaluateAsync(
        int studentId, string semester, string schoolYear)
    {
        var avg = await CalcSemesterAverageAsync(studentId, semester, schoolYear);
        var conduct = await _db.Conducts
            .Where(c => c.StudentID == studentId && c.Semester == semester && c.SchoolYear == schoolYear)
            .Select(c => c.ConductGrade)
            .FirstOrDefaultAsync() ?? "Chưa đánh giá";

        string rank = "Chưa xếp loại"; bool promoted = false;
        if (avg is not null)
        {
            rank = avg switch { >= 8.0 => "Giỏi", >= 6.5 => "Khá", >= 5.0 => "Trung bình", >= 3.5 => "Yếu", _ => "Kém" };
            promoted = avg >= 5.0 && !string.Equals(conduct, "Yếu", StringComparison.OrdinalIgnoreCase);
        }
        return (avg, $"{rank} (HK: {conduct})", promoted);
    }
}
