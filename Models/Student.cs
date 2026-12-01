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
    public string NameBn { get; set; } = "";
    public string NameEn { get; set; } = "";
    public string Gender { get; set; } = "";
    public string BloodGroup { get; set; } = "";
    public string DateOfBirth { get; set; } = "";
    public string BirthOrNidType { get; set; } = "জন্ম নিবন্ধন";
    public string BirthOrNidNumber { get; set; } = "";
    public string FatherNameBn { get; set; } = "";
    public string FatherNameEn { get; set; } = "";
    public string MotherNameBn { get; set; } = "";
    public string MotherNameEn { get; set; } = "";
    public string AddressBn { get; set; } = "";
    public string AddressEn { get; set; } = "";
    public string FatherMobile { get; set; } = "";
    public string MotherMobile { get; set; } = "";
    public string PreviousSchool { get; set; } = "";
    public string PreviousClass { get; set; } = "";
    public string PreviousResult { get; set; } = "";
    public string AdmissionDate { get; set; } = "";
    public string PhotoPath { get; set; } = "";
}
