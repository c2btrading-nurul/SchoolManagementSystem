namespace SchoolManagementSystem.Models;

public sealed class Exam
{
    public int Id { get; set; }
    public string ExamName { get; set; } = "";
    public int ExamYear { get; set; }
    public string ExamType { get; set; } = "";
    public string ClassName { get; set; } = "";
    public string GroupName { get; set; } = "";
    public string Section { get; set; } = "";
    public string DisplayName => $"{ExamName} ({ExamYear}) — {ClassName}" +
        (string.IsNullOrWhiteSpace(GroupName) ? "" : $" / {GroupName}") +
        (string.IsNullOrWhiteSpace(Section) ? "" : $" / {Section}");
}

public sealed class GradeRule
{
    public int Id { get; set; }
    public double MinMark { get; set; }
    public double MaxMark { get; set; }
    public string Grade { get; set; } = "";
    public double GPA { get; set; }
}
