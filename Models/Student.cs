namespace SchoolManagementSystem.Models;

public sealed class Student
{
    public int Id { get; set; }
    public string ClassName { get; set; } = "";
    public string Section { get; set; } = "";
    public string GroupName { get; set; } = "";
    public string Roll { get; set; } = "";
    public string Name { get; set; } = "";
    public string SchoolName { get; set; } = "";
}
