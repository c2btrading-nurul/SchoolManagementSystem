using System.IO;
using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services;

public static class StudentService
{
    private const string SelectColumns = "Id,ClassName,Section,GroupName,Roll,Name,SchoolName,NameBn,NameEn,Gender,BloodGroup,DateOfBirth,BirthOrNidType,BirthOrNidNumber,FatherNameBn,FatherNameEn,MotherNameBn,MotherNameEn,AddressBn,AddressEn,FatherMobile,MotherMobile,PreviousSchool,PreviousClass,PreviousResult,AdmissionDate,PhotoPath";

    public static int Count()
    {
        using var c = new SqliteConnection(Database.ConnectionString); c.Open();
        using var cmd = c.CreateCommand(); cmd.CommandText = "SELECT COUNT(*) FROM Students WHERE IsArchived=0 AND IsDeleted=0";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static List<Student> GetAll()
    {
        var list = new List<Student>();
        using var c = new SqliteConnection(Database.ConnectionString); c.Open();
        using var cmd = c.CreateCommand(); cmd.CommandText = $"SELECT {SelectColumns} FROM Students WHERE IsArchived=0 AND IsDeleted=0 ORDER BY ClassName,Section,CAST(Roll AS INTEGER),Roll";
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(ReadStudent(r));
        return list;
    }

    public static Student? GetById(int id)
    {
        using var c = new SqliteConnection(Database.ConnectionString); c.Open();
        using var cmd = c.CreateCommand(); cmd.CommandText = $"SELECT {SelectColumns} FROM Students WHERE Id=$id"; cmd.Parameters.AddWithValue("$id", id);
        using var r = cmd.ExecuteReader(); return r.Read() ? ReadStudent(r) : null;
    }

    private static Student ReadStudent(SqliteDataReader r) => new()
    {
        Id=r.GetInt32(0), ClassName=r.GetString(1), Section=r.GetString(2), GroupName=r.GetString(3), Roll=r.GetString(4), Name=r.GetString(5), SchoolName=r.GetString(6),
        NameBn=r.GetString(7), NameEn=r.GetString(8), Gender=r.GetString(9), BloodGroup=r.GetString(10), DateOfBirth=r.GetString(11), BirthOrNidType=r.GetString(12), BirthOrNidNumber=r.GetString(13),
        FatherNameBn=r.GetString(14), FatherNameEn=r.GetString(15), MotherNameBn=r.GetString(16), MotherNameEn=r.GetString(17), AddressBn=r.GetString(18), AddressEn=r.GetString(19),
        FatherMobile=r.GetString(20), MotherMobile=r.GetString(21), PreviousSchool=r.GetString(22), PreviousClass=r.GetString(23), PreviousResult=r.GetString(24), AdmissionDate=r.GetString(25), PhotoPath=r.GetString(26)
    };

    public static void Save(Student s)
    {
        using var c = new SqliteConnection(Database.ConnectionString); c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = s.Id == 0 ? $"INSERT INTO Students(ClassName,Section,GroupName,Roll,Name,SchoolName,NameBn,NameEn,Gender,BloodGroup,DateOfBirth,BirthOrNidType,BirthOrNidNumber,FatherNameBn,FatherNameEn,MotherNameBn,MotherNameEn,AddressBn,AddressEn,FatherMobile,MotherMobile,PreviousSchool,PreviousClass,PreviousResult,AdmissionDate,PhotoPath) VALUES($ClassName,$Section,$GroupName,$Roll,$Name,$SchoolName,$NameBn,$NameEn,$Gender,$BloodGroup,$DateOfBirth,$BirthOrNidType,$BirthOrNidNumber,$FatherNameBn,$FatherNameEn,$MotherNameBn,$MotherNameEn,$AddressBn,$AddressEn,$FatherMobile,$MotherMobile,$PreviousSchool,$PreviousClass,$PreviousResult,$AdmissionDate,$PhotoPath)" : "UPDATE Students SET ClassName=$ClassName,Section=$Section,GroupName=$GroupName,Roll=$Roll,Name=$Name,SchoolName=$SchoolName,NameBn=$NameBn,NameEn=$NameEn,Gender=$Gender,BloodGroup=$BloodGroup,DateOfBirth=$DateOfBirth,BirthOrNidType=$BirthOrNidType,BirthOrNidNumber=$BirthOrNidNumber,FatherNameBn=$FatherNameBn,FatherNameEn=$FatherNameEn,MotherNameBn=$MotherNameBn,MotherNameEn=$MotherNameEn,AddressBn=$AddressBn,AddressEn=$AddressEn,FatherMobile=$FatherMobile,MotherMobile=$MotherMobile,PreviousSchool=$PreviousSchool,PreviousClass=$PreviousClass,PreviousResult=$PreviousResult,AdmissionDate=$AdmissionDate,PhotoPath=$PhotoPath WHERE Id=$Id";
        void Add(string key, object value) => cmd.Parameters.AddWithValue("$"+key, value ?? "");
        Add("ClassName",s.ClassName); Add("Section",s.Section); Add("GroupName",s.GroupName); Add("Roll",s.Roll); Add("Name",string.IsNullOrWhiteSpace(s.NameBn)?s.NameEn:s.NameBn); Add("SchoolName",s.SchoolName);
        Add("NameBn",s.NameBn); Add("NameEn",s.NameEn); Add("Gender",s.Gender); Add("BloodGroup",s.BloodGroup); Add("DateOfBirth",s.DateOfBirth); Add("BirthOrNidType",s.BirthOrNidType); Add("BirthOrNidNumber",s.BirthOrNidNumber);
        Add("FatherNameBn",s.FatherNameBn); Add("FatherNameEn",s.FatherNameEn); Add("MotherNameBn",s.MotherNameBn); Add("MotherNameEn",s.MotherNameEn); Add("AddressBn",s.AddressBn); Add("AddressEn",s.AddressEn);
        Add("FatherMobile",s.FatherMobile); Add("MotherMobile",s.MotherMobile); Add("PreviousSchool",s.PreviousSchool); Add("PreviousClass",s.PreviousClass); Add("PreviousResult",s.PreviousResult); Add("AdmissionDate",s.AdmissionDate); Add("PhotoPath",s.PhotoPath);
        if (s.Id != 0) Add("Id",s.Id);
        cmd.ExecuteNonQuery();
    }

    public static int ImportExcel(string path)
    {
        using var workbook = new XLWorkbook(path); var ws = workbook.Worksheet(1);
        var headerRow = ws.FirstRowUsed()?.RowNumber() ?? throw new InvalidDataException("Excel ফাইলটি খালি।");
        var headers = ws.Row(headerRow).CellsUsed().ToDictionary(x=>x.GetString().Trim().ToLowerInvariant(),x=>x.Address.ColumnNumber);
        int Find(params string[] names) { foreach(var n in names) if(headers.TryGetValue(n.ToLowerInvariant(),out var col)) return col; return 0; }
        int classCol=Find("class","শ্রেণি","শ্রেনি"), rollCol=Find("roll","রোল"), nameCol=Find("name","নাম"), sectionCol=Find("section","সেকশন"), groupCol=Find("group","গ্রুপ"), nameEnCol=Find("name en","english name"), fatherCol=Find("father mobile"), motherCol=Find("mother mobile"), prevSchoolCol=Find("previous school"), prevClassCol=Find("previous class"), prevResultCol=Find("previous result");
        if(classCol==0||rollCol==0||nameCol==0) throw new InvalidDataException("Class, Roll, Name কলাম থাকা আবশ্যক।");
        int count=0; using var c=new SqliteConnection(Database.ConnectionString); c.Open(); using var tx=c.BeginTransaction();
        for(int row=headerRow+1;row<=(ws.LastRowUsed()?.RowNumber()??headerRow);row++) {
            string cl=ws.Cell(row,classCol).GetFormattedString().Trim(), roll=ws.Cell(row,rollCol).GetFormattedString().Trim(), name=ws.Cell(row,nameCol).GetString().Trim(); if(cl==""&&roll==""&&name=="") continue; if(cl==""||roll==""||name=="") continue;
            using var cmd=c.CreateCommand(); cmd.Transaction=tx; cmd.CommandText="INSERT INTO Students(ClassName,Section,GroupName,Roll,Name,NameBn,NameEn,FatherMobile,MotherMobile,PreviousSchool,PreviousClass,PreviousResult) VALUES($c,$s,$g,$r,$n,$n,$en,$fm,$mm,$ps,$pc,$pr) ON CONFLICT(ClassName,Section,Roll) DO UPDATE SET Name=excluded.Name,NameBn=excluded.NameBn,NameEn=excluded.NameEn,GroupName=excluded.GroupName,FatherMobile=excluded.FatherMobile,MotherMobile=excluded.MotherMobile,PreviousSchool=excluded.PreviousSchool,PreviousClass=excluded.PreviousClass,PreviousResult=excluded.PreviousResult";
            cmd.Parameters.AddWithValue("$c",cl); cmd.Parameters.AddWithValue("$s",sectionCol==0?"":ws.Cell(row,sectionCol).GetString().Trim()); cmd.Parameters.AddWithValue("$g",groupCol==0?"":ws.Cell(row,groupCol).GetString().Trim()); cmd.Parameters.AddWithValue("$r",roll); cmd.Parameters.AddWithValue("$n",name); cmd.Parameters.AddWithValue("$en",nameEnCol==0?"":ws.Cell(row,nameEnCol).GetString().Trim()); cmd.Parameters.AddWithValue("$fm",fatherCol==0?"":ws.Cell(row,fatherCol).GetString().Trim()); cmd.Parameters.AddWithValue("$mm",motherCol==0?"":ws.Cell(row,motherCol).GetString().Trim()); cmd.Parameters.AddWithValue("$ps",prevSchoolCol==0?"":ws.Cell(row,prevSchoolCol).GetString().Trim()); cmd.Parameters.AddWithValue("$pc",prevClassCol==0?"":ws.Cell(row,prevClassCol).GetString().Trim()); cmd.Parameters.AddWithValue("$pr",prevResultCol==0?"":ws.Cell(row,prevResultCol).GetString().Trim()); count+=cmd.ExecuteNonQuery();
        } tx.Commit(); return count;
    }

    public static void CreateTemplate(string path)
    {
        using var wb=new XLWorkbook(); var ws=wb.Worksheets.Add("Students"); string[] headers=["Class","Section","Group","Roll","Name","Name EN","Father Mobile","Mother Mobile","Previous School","Previous Class","Previous Result"];
        for(int i=0;i<headers.Length;i++){ws.Cell(1,i+1).Value=headers[i];ws.Cell(1,i+1).Style.Font.Bold=true;ws.Cell(1,i+1).Style.Fill.BackgroundColor=XLColor.LightBlue;}
        ws.Cell(2,1).Value="৬ষ্ঠ";ws.Cell(2,2).Value="A";ws.Cell(2,4).Value="1";ws.Cell(2,5).Value="শিক্ষার্থীর নাম";ws.Columns().AdjustToContents();wb.SaveAs(path);
    }

    public static List<Student> GetArchived()
    {
        var items = new List<Student>();
        using var c = new SqliteConnection(Database.ConnectionString); c.Open();
        using var cmd = c.CreateCommand(); cmd.CommandText = $"SELECT {SelectColumns} FROM Students WHERE IsArchived=1 AND IsDeleted=0 ORDER BY ClassName,Section,CAST(Roll AS INTEGER)";
        using var r = cmd.ExecuteReader(); while (r.Read()) items.Add(ReadStudent(r)); return items;
    }

    public static List<Student> GetDeleted()
    {
        var items = new List<Student>();
        using var c = new SqliteConnection(Database.ConnectionString); c.Open();
        using var cmd = c.CreateCommand(); cmd.CommandText = $"SELECT {SelectColumns} FROM Students WHERE IsDeleted=1 ORDER BY ClassName,Section,CAST(Roll AS INTEGER)";
        using var r = cmd.ExecuteReader(); while (r.Read()) items.Add(ReadStudent(r)); return items;
    }

    public static void SetArchived(int id, bool archived)
    {
        using var c = new SqliteConnection(Database.ConnectionString); c.Open(); using var cmd = c.CreateCommand();
        cmd.CommandText = "UPDATE Students SET IsArchived=$v WHERE Id=$id AND IsDeleted=0"; cmd.Parameters.AddWithValue("$v", archived ? 1 : 0); cmd.Parameters.AddWithValue("$id", id); cmd.ExecuteNonQuery();
    }

    public static void SoftDelete(int id)
    {
        using var c = new SqliteConnection(Database.ConnectionString); c.Open(); using var cmd = c.CreateCommand();
        cmd.CommandText = "UPDATE Students SET IsDeleted=1,IsArchived=0 WHERE Id=$id"; cmd.Parameters.AddWithValue("$id", id); cmd.ExecuteNonQuery();
    }

    public static void RestoreDeleted(int id)
    {
        using var c = new SqliteConnection(Database.ConnectionString); c.Open(); using var cmd = c.CreateCommand();
        cmd.CommandText = "UPDATE Students SET IsDeleted=0 WHERE Id=$id"; cmd.Parameters.AddWithValue("$id", id); cmd.ExecuteNonQuery();
    }

    public static void PermanentlyDelete(int id)
    {
        using var c = new SqliteConnection(Database.ConnectionString); c.Open(); using var cmd = c.CreateCommand();
        cmd.CommandText = "DELETE FROM Students WHERE Id=$id AND IsDeleted=1"; cmd.Parameters.AddWithValue("$id", id); cmd.ExecuteNonQuery();
    }
}
