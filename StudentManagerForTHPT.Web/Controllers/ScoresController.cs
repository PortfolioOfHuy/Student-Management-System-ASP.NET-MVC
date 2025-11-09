using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagerForTHPT.BLL.Interface;
using StudentManagerForTHPT.BLL.ViewModels;
using StudentManagerForTHPT.DAL.Data;

public class ScoresController : Controller
{
    private readonly AppDbContext _db;
    private readonly IGradeService _grade;
    public ScoresController(AppDbContext db, IGradeService grade) { _db = db; _grade = grade; }

    // GET: tải danh sách học sinh của lớp để nhập điểm cho 1 môn
    [HttpGet]
    public async Task<IActionResult> Entry(int classId, int subjectId, string? semester, string? schoolYear)
    {
        semester ??= GetCurrentSemester();   // tự động nếu không truyền
        schoolYear ??= GetCurrentSchoolYear();

        // Lấy danh sách học sinh của lớp
        var students = await _db.Students
            .Where(s => s.ClassID == classId)
            .OrderBy(s => s.FullName)
            .Select(s => new { s.StudentID, s.StudentCode, s.FullName })
            .ToListAsync();

        var studentIds = students.Select(s => s.StudentID).ToList();

        // Lấy điểm chỉ của HS trong lớp cho đúng môn/học kỳ/năm (tránh lấy thừa)
        var scores = await _db.Scores
            .Where(s => studentIds.Contains(s.StudentID)
                     && s.SubjectID == subjectId
                     && s.Semester == semester
                     && s.SchoolYear == schoolYear)
            .ToListAsync();

        // Truy cập O(1) theo StudentID
        var scoreByStudent = scores.ToDictionary(x => x.StudentID, x => x);

        var vm = new ScoreEntryViewModel
        {
            ClassID = classId,
            SubjectID = subjectId,
            Semester = semester,
            SchoolYear = schoolYear,
            Rows = students.Select(st =>
            {
                scoreByStudent.TryGetValue(st.StudentID, out var sc);
                return new ScoreEntryRow
                {
                    StudentID = st.StudentID,
                    StudentCode = st.StudentCode,
                    FullName = st.FullName,
                    RegularScore = sc?.RegularScore,
                    MidtermScore = sc?.MidtermScore,
                    FinalScore = sc?.FinalScore,
                    SubjectAverage = _grade.CalcSubjectAverage(sc?.RegularScore, sc?.MidtermScore, sc?.FinalScore)
                };
            }).ToList()
        };

        return View(vm);
    }

    private static string GetCurrentSchoolYear()
    {
        var today = DateTime.Today;
        int start = today.Month >= 8 ? today.Year : today.Year - 1; // năm học bắt đầu từ tháng 8
        return $"{start}-{start + 1}";
    }

    private static string GetCurrentSemester()
    {
        var m = DateTime.Today.Month;
        // ví dụ: HK1 (Aug–Dec), HK2 (Jan–May). Tùy trường bạn điều chỉnh.
        return (m >= 8 || m <= 12) ? "HK1" : "HK2";
    }

    private void PutPeriodToViewBag(string semester, string schoolYear, int classId)
    {
        ViewBag.Semester = semester;
        ViewBag.SchoolYear = schoolYear;
        ViewBag.ClassId = classId;
    }

    // POST: lưu hàng loạt
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Entry(ScoreEntryViewModel vm)
    {
        foreach (var r in vm.Rows)
        {
            var sc = await _db.Scores.FirstOrDefaultAsync(x =>
                x.StudentID == r.StudentID && x.SubjectID == vm.SubjectID &&
                x.Semester == vm.Semester && x.SchoolYear == vm.SchoolYear);
            if (sc is null)
            {
                sc = new StudentManagerForTHPT.DAL.Entities.Score
                {
                    StudentID = r.StudentID,
                    SubjectID = vm.SubjectID,
                    Semester = vm.Semester,
                    SchoolYear = vm.SchoolYear
                };
                _db.Scores.Add(sc);
            }
            sc.RegularScore = r.RegularScore; sc.MidtermScore = r.MidtermScore; sc.FinalScore = r.FinalScore;
        }
        await _db.SaveChangesAsync();
        TempData["msg"] = "Đã lưu điểm.";
        return RedirectToAction(nameof(Entry), new { vm.ClassID, vm.SubjectID, vm.Semester, vm.SchoolYear });
    }

    public async Task<IActionResult> ClassSummary(int classId, string? semester, string? schoolYear)
    {
        semester ??= GetCurrentSemester();
        schoolYear ??= GetCurrentSchoolYear();
        PutPeriodToViewBag(semester, schoolYear, classId);

        var students = await _db.Students
            .Where(s => s.ClassID == classId)
            .OrderBy(s => s.FullName)
            .Select(s => new { s.StudentID, s.StudentCode, s.FullName })
            .ToListAsync();

        var data = new List<object>();
        foreach (var st in students)
        {
            var avg = await _grade.CalcSemesterAverageAsync(st.StudentID, semester, schoolYear);
            data.Add(new { st.StudentCode, st.FullName, Average = avg });
        }
        return View(data);
    }

    public async Task<IActionResult> Promotion(int classId, string? semester, string? schoolYear)
    {
        semester ??= GetCurrentSemester();
        schoolYear ??= GetCurrentSchoolYear();
        PutPeriodToViewBag(semester, schoolYear, classId);

        var students = await _db.Students
            .Where(s => s.ClassID == classId)
            .OrderBy(s => s.FullName)
            .Select(s => new { s.StudentID, s.StudentCode, s.FullName })
            .ToListAsync();

        var rows = new List<object>();
        foreach (var st in students)
        {
            var (avg, rank, promoted) = await _grade.EvaluateAsync(st.StudentID, semester, schoolYear);
            rows.Add(new { st.StudentCode, st.FullName, Average = avg, Rank = rank, Result = promoted ? "Được lên lớp" : "Xem xét" });
        }
        return View(rows);
    }
}
