namespace SchoolManagementSystem.Models;

public sealed class SubjectRecord
{
    public int Id { get; set; }
    public string ClassName { get; set; } = "";
    public string GroupName { get; set; } = "";
    public string SubjectName { get; set; } = "";
    public string SubjectCode { get; set; } = "";
    public double FullMark { get; set; } = 100;
    public double PassMark { get; set; } = 33;
    public bool IsOptional { get; set; }
}

public sealed class AcademicRow
{
    public int StudentId { get; set; }
    public string Roll { get; set; } = "";
    public string StudentName { get; set; } = "";
    public string SubjectName { get; set; } = "";
    public double Marks { get; set; }
    public double FullMark { get; set; } = 100;
    public string Grade { get; set; } = "";
    public double GPA { get; set; }
    public double Total { get; set; }
    public int Merit { get; set; }
}

public sealed class AdmitCardInfo
{
    public int ExamId { get; set; }
    public string ExamDate { get; set; } = "";
    public string ExamTime { get; set; } = "";
    public string RoomNumber { get; set; } = "";
    public string SeatInfo { get; set; } = "";
    public string Instructions { get; set; } = "";
}
