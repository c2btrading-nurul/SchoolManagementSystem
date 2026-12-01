using Microsoft.Data.Sqlite;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services;

public static class AcademicService
{
    public static List<SubjectRecord> GetSubjects(string className = "", string group = "")
    {
        var result = new List<SubjectRecord>();
        using var c = new SqliteConnection(Database.ConnectionString); c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT Id,ClassName,GroupName,SubjectName,SubjectCode,FullMark,PassMark,IsOptional FROM ClassSubjects WHERE ($class='' OR ClassName=$class) AND ($group='' OR GroupName='' OR GroupName=$group) ORDER BY ClassName,SubjectName";
        cmd.Parameters.AddWithValue("$class", className); cmd.Parameters.AddWithValue("$group", group);
        using var r = cmd.ExecuteReader();
        while (r.Read()) result.Add(new SubjectRecord { Id=r.GetInt32(0), ClassName=r.GetString(1), GroupName=r.GetString(2), SubjectName=r.GetString(3), SubjectCode=r.GetString(4), FullMark=r.GetDouble(5), PassMark=r.GetDouble(6), IsOptional=r.GetInt32(7)!=0 });
        return result;
    }

    public static void SaveSubject(SubjectRecord s)
    {
        if (string.IsNullOrWhiteSpace(s.ClassName) || string.IsNullOrWhiteSpace(s.SubjectName)) throw new InvalidOperationException("শ্রেণি ও বিষয়ের নাম আবশ্যক।");
        if (s.FullMark <= 0 || s.PassMark < 0 || s.PassMark > s.FullMark) throw new InvalidOperationException("পূর্ণমান ও পাস নম্বর যাচাই করুন।");
        using var c = new SqliteConnection(Database.ConnectionString); c.Open(); using var cmd = c.CreateCommand();
        cmd.CommandText = "INSERT INTO ClassSubjects(ClassName,GroupName,SubjectName,SubjectCode,FullMark,PassMark,IsOptional) VALUES($c,$g,$s,$code,$full,$pass,$opt) ON CONFLICT(ClassName,GroupName,SubjectName) DO UPDATE SET SubjectCode=excluded.SubjectCode,FullMark=excluded.FullMark,PassMark=excluded.PassMark,IsOptional=excluded.IsOptional";
        cmd.Parameters.AddWithValue("$c",s.ClassName); cmd.Parameters.AddWithValue("$g",s.GroupName); cmd.Parameters.AddWithValue("$s",s.SubjectName); cmd.Parameters.AddWithValue("$code",s.SubjectCode); cmd.Parameters.AddWithValue("$full",s.FullMark); cmd.Parameters.AddWithValue("$pass",s.PassMark); cmd.Parameters.AddWithValue("$opt",s.IsOptional?1:0); cmd.ExecuteNonQuery();
    }

    public static void DeleteSubject(int id) { using var c=new SqliteConnection(Database.ConnectionString); c.Open(); using var cmd=c.CreateCommand(); cmd.CommandText="DELETE FROM ClassSubjects WHERE Id=$id"; cmd.Parameters.AddWithValue("$id",id); cmd.ExecuteNonQuery(); }

    public static List<AcademicRow> GetMarks(int examId, string subjectName = "")
    {
        var rows = new List<AcademicRow>();
        using var c=new SqliteConnection(Database.ConnectionString); c.Open(); using var cmd=c.CreateCommand();
        cmd.CommandText="""SELECT s.Id,s.Roll,COALESCE(NULLIF(s.NameBn,''),s.Name),m.SubjectName,COALESCE(m.Marks,0),COALESCE(m.FullMark,100) FROM Students s LEFT JOIN ExamMarks m ON m.StudentId=s.Id AND m.ExamId=$exam AND ($subject='' OR m.SubjectName=$subject) WHERE s.IsArchived=0 AND s.IsDeleted=0 AND EXISTS(SELECT 1 FROM Exams e WHERE e.Id=$exam AND e.ClassName=s.ClassName AND (e.GroupName='' OR e.GroupName=s.GroupName) AND (e.Section='' OR e.Section=s.Section)) ORDER BY CAST(s.Roll AS INTEGER),s.Roll,m.SubjectName""";
        cmd.Parameters.AddWithValue("$exam",examId); cmd.Parameters.AddWithValue("$subject",subjectName); using var r=cmd.ExecuteReader(); while(r.Read()) rows.Add(new AcademicRow{StudentId=r.GetInt32(0),Roll=r.GetString(1),StudentName=r.GetString(2),SubjectName=r.IsDBNull(3)?"":r.GetString(3),Marks=r.IsDBNull(4)?0:r.GetDouble(4),FullMark=r.IsDBNull(5)?100:r.GetDouble(5)}); return rows;
    }

    public static void SaveMark(int examId,int studentId,string subject,double marks,double fullMark)
    {
        if(string.IsNullOrWhiteSpace(subject)||fullMark<=0||marks<0||marks>fullMark) throw new InvalidOperationException("বিষয়, নম্বর ও পূর্ণমান যাচাই করুন।");
        using var c=new SqliteConnection(Database.ConnectionString); c.Open(); using var cmd=c.CreateCommand();
        cmd.CommandText="INSERT INTO ExamMarks(ExamId,StudentId,SubjectName,Marks,FullMark) VALUES($e,$s,$sub,$m,$f) ON CONFLICT(ExamId,StudentId,SubjectName) DO UPDATE SET Marks=excluded.Marks,FullMark=excluded.FullMark";
        cmd.Parameters.AddWithValue("$e",examId);cmd.Parameters.AddWithValue("$s",studentId);cmd.Parameters.AddWithValue("$sub",subject.Trim());cmd.Parameters.AddWithValue("$m",marks);cmd.Parameters.AddWithValue("$f",fullMark);cmd.ExecuteNonQuery();
    }

    public static List<AcademicRow> GetResults(int examId)
    {
        var students = new Dictionary<int,AcademicRow>(); var marks = new Dictionary<int,List<(double mark,double full,string subject)>>();
        using var c=new SqliteConnection(Database.ConnectionString); c.Open(); using var cmd=c.CreateCommand();
        cmd.CommandText="""SELECT s.Id,s.Roll,COALESCE(NULLIF(s.NameBn,''),s.Name),m.SubjectName,m.Marks,m.FullMark FROM Students s JOIN Exams e ON e.Id=$e AND e.ClassName=s.ClassName AND (e.GroupName='' OR e.GroupName=s.GroupName) AND (e.Section='' OR e.Section=s.Section) LEFT JOIN ExamMarks m ON m.StudentId=s.Id AND m.ExamId=e.Id WHERE s.IsArchived=0 AND s.IsDeleted=0 ORDER BY CAST(s.Roll AS INTEGER),s.Roll"""; cmd.Parameters.AddWithValue("$e",examId);
        using(var r=cmd.ExecuteReader()) while(r.Read()){int id=r.GetInt32(0); if(!students.ContainsKey(id)){students[id]=new AcademicRow{StudentId=id,Roll=r.GetString(1),StudentName=r.GetString(2)};marks[id]=new();} if(!r.IsDBNull(3))marks[id].Add((r.GetDouble(4),r.GetDouble(5),r.GetString(3)));}
        var rules=ExamService.GetGradeRules(examId); var output=new List<AcademicRow>();
        var exam = ExamService.GetAll().FirstOrDefault(x => x.Id == examId);
        var passMarks = exam == null ? new Dictionary<string,double>() : GetSubjects(exam.ClassName, exam.GroupName).GroupBy(x => x.SubjectName, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.GroupName == exam.GroupName).First().PassMark, StringComparer.OrdinalIgnoreCase);
        foreach(var pair in students){var list=marks[pair.Key];double total=list.Sum(x=>x.mark);bool failed=list.Any(x=>x.mark < (passMarks.TryGetValue(x.subject,out var p) ? p : x.full*0.33));double percent=list.Sum(x=>x.full)>0?total/list.Sum(x=>x.full)*100:0;var rule=rules.FirstOrDefault(x=>percent>=x.MinMark&&percent<=x.MaxMark);pair.Value.Total=total;pair.Value.GPA=failed?0:(rule?.GPA??0);pair.Value.Grade=failed?"F":(rule?.Grade??"N/A");output.Add(pair.Value);}
        int rank=0;double? last=null;foreach(var row in output.OrderByDescending(x=>x.Total).ThenBy(x=>int.TryParse(x.Roll,out var n)?n:int.MaxValue)){if(last!=row.Total)rank++;row.Merit=rank;last=row.Total;}return output.OrderBy(x=>x.Merit).ToList();
    }

    public static AdmitCardInfo GetAdmitInfo(int examId)
    {
        using var c=new SqliteConnection(Database.ConnectionString);c.Open();using var cmd=c.CreateCommand();cmd.CommandText="SELECT ExamDate,ExamTime,RoomNumber,SeatInfo,Instructions FROM AdmitCardDetails WHERE ExamId=$id";cmd.Parameters.AddWithValue("$id",examId);using var r=cmd.ExecuteReader();if(!r.Read())return new AdmitCardInfo{ExamId=examId};return new AdmitCardInfo{ExamId=examId,ExamDate=r.GetString(0),ExamTime=r.GetString(1),RoomNumber=r.GetString(2),SeatInfo=r.GetString(3),Instructions=r.GetString(4)};
    }
    public static void SaveAdmitInfo(AdmitCardInfo a)
    {
        using var c=new SqliteConnection(Database.ConnectionString);c.Open();using var cmd=c.CreateCommand();cmd.CommandText="INSERT INTO AdmitCardDetails(ExamId,ExamDate,ExamTime,RoomNumber,SeatInfo,Instructions) VALUES($id,$d,$t,$r,$s,$i) ON CONFLICT(ExamId) DO UPDATE SET ExamDate=excluded.ExamDate,ExamTime=excluded.ExamTime,RoomNumber=excluded.RoomNumber,SeatInfo=excluded.SeatInfo,Instructions=excluded.Instructions";cmd.Parameters.AddWithValue("$id",a.ExamId);cmd.Parameters.AddWithValue("$d",a.ExamDate);cmd.Parameters.AddWithValue("$t",a.ExamTime);cmd.Parameters.AddWithValue("$r",a.RoomNumber);cmd.Parameters.AddWithValue("$s",a.SeatInfo);cmd.Parameters.AddWithValue("$i",a.Instructions);cmd.ExecuteNonQuery();
    }
}
