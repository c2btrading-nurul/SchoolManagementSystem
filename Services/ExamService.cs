using Microsoft.Data.Sqlite;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services;

public static class ExamService
{
    public static List<Exam> GetAll()
    {
        var items = new List<Exam>();
        using var c = new SqliteConnection(Database.ConnectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            SELECT Id, ExamName, ExamYear, ExamType, ClassName, GroupName, Section
            FROM Exams ORDER BY ExamYear DESC, Id DESC
            """;
        using var r = cmd.ExecuteReader();
        while (r.Read())
            items.Add(new Exam
            {
                Id = r.GetInt32(0), ExamName = r.GetString(1), ExamYear = r.GetInt32(2),
                ExamType = r.GetString(3), ClassName = r.GetString(4),
                GroupName = r.GetString(5), Section = r.GetString(6)
            });
        return items;
    }

    public static List<GradeRule> GetGradeRules(int examId)
    {
        var rules = new List<GradeRule>();
        using var c = new SqliteConnection(Database.ConnectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            SELECT Id, MinMark, MaxMark, Grade, GPA
            FROM ExamGradeRules WHERE ExamId=$id ORDER BY MinMark DESC
            """;
        cmd.Parameters.AddWithValue("$id", examId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            rules.Add(new GradeRule { Id=r.GetInt32(0), MinMark=r.GetDouble(1),
                MaxMark=r.GetDouble(2), Grade=r.GetString(3), GPA=r.GetDouble(4) });
        return rules;
    }

    public static void Save(Exam exam, IEnumerable<GradeRule> gradeRules)
    {
        var rules = gradeRules.ToList();
        Validate(exam, rules);

        using var c = new SqliteConnection(Database.ConnectionString);
        c.Open();
        using var tx = c.BeginTransaction();

        if (exam.Id == 0)
        {
            using var insert = c.CreateCommand();
            insert.Transaction = tx;
            insert.CommandText = """
                INSERT INTO Exams(ExamName, ExamYear, ExamType, ClassName, GroupName, Section)
                VALUES($name,$year,$type,$class,$group,$section);
                SELECT last_insert_rowid();
                """;
            AddExamParameters(insert, exam);
            exam.Id = Convert.ToInt32((long)insert.ExecuteScalar()!);
        }
        else
        {
            using var update = c.CreateCommand();
            update.Transaction = tx;
            update.CommandText = """
                UPDATE Exams SET ExamName=$name, ExamYear=$year, ExamType=$type,
                ClassName=$class, GroupName=$group, Section=$section WHERE Id=$id
                """;
            AddExamParameters(update, exam);
            update.Parameters.AddWithValue("$id", exam.Id);
            update.ExecuteNonQuery();
        }

        using (var delete = c.CreateCommand())
        {
            delete.Transaction = tx;
            delete.CommandText = "DELETE FROM ExamGradeRules WHERE ExamId=$id";
            delete.Parameters.AddWithValue("$id", exam.Id);
            delete.ExecuteNonQuery();
        }

        foreach (var rule in rules)
        {
            using var insertRule = c.CreateCommand();
            insertRule.Transaction = tx;
            insertRule.CommandText = """
                INSERT INTO ExamGradeRules(ExamId, MinMark, MaxMark, Grade, GPA)
                VALUES($examId,$min,$max,$grade,$gpa)
                """;
            insertRule.Parameters.AddWithValue("$examId", exam.Id);
            insertRule.Parameters.AddWithValue("$min", rule.MinMark);
            insertRule.Parameters.AddWithValue("$max", rule.MaxMark);
            insertRule.Parameters.AddWithValue("$grade", rule.Grade.Trim());
            insertRule.Parameters.AddWithValue("$gpa", rule.GPA);
            insertRule.ExecuteNonQuery();
        }
        tx.Commit();
    }

    public static void Delete(int examId)
    {
        using var c = new SqliteConnection(Database.ConnectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "DELETE FROM Exams WHERE Id=$id";
        cmd.Parameters.AddWithValue("$id", examId);
        cmd.ExecuteNonQuery();
    }

    private static void AddExamParameters(SqliteCommand cmd, Exam e)
    {
        cmd.Parameters.AddWithValue("$name", e.ExamName.Trim());
        cmd.Parameters.AddWithValue("$year", e.ExamYear);
        cmd.Parameters.AddWithValue("$type", e.ExamType.Trim());
        cmd.Parameters.AddWithValue("$class", e.ClassName.Trim());
        cmd.Parameters.AddWithValue("$group", e.GroupName.Trim());
        cmd.Parameters.AddWithValue("$section", e.Section.Trim());
    }

    private static void Validate(Exam exam, List<GradeRule> rules)
    {
        if (string.IsNullOrWhiteSpace(exam.ExamName) || string.IsNullOrWhiteSpace(exam.ClassName))
            throw new InvalidOperationException("পরীক্ষার নাম ও শ্রেণি আবশ্যক।");
        if (exam.ExamYear < 2000 || exam.ExamYear > 2200)
            throw new InvalidOperationException("সঠিক পরীক্ষার সাল লিখুন।");
        if (rules.Count == 0)
            throw new InvalidOperationException("কমপক্ষে একটি গ্রেডিং নিয়ম থাকতে হবে।");
        foreach (var rule in rules)
        {
            if (rule.MinMark < 0 || rule.MaxMark > 100 || rule.MinMark > rule.MaxMark ||
                string.IsNullOrWhiteSpace(rule.Grade) || rule.GPA < 0 || rule.GPA > 5)
                throw new InvalidOperationException("গ্রেডিং টেবিলের নম্বরসীমা, গ্রেড ও GPA যাচাই করুন।");
        }
        var ordered = rules.OrderBy(x => x.MinMark).ToList();
        for (int i = 1; i < ordered.Count; i++)
            if (ordered[i].MinMark <= ordered[i - 1].MaxMark)
                throw new InvalidOperationException("গ্রেডিং নম্বরসীমা একে অপরের সঙ্গে overlap করতে পারবে না।");
    }

    public static List<GradeRule> DefaultBangladeshRules() =>
    [
        new() { MinMark=80, MaxMark=100, Grade="A+", GPA=5.00 },
        new() { MinMark=70, MaxMark=79.99, Grade="A", GPA=4.00 },
        new() { MinMark=60, MaxMark=69.99, Grade="A-", GPA=3.50 },
        new() { MinMark=50, MaxMark=59.99, Grade="B", GPA=3.00 },
        new() { MinMark=40, MaxMark=49.99, Grade="C", GPA=2.00 },
        new() { MinMark=33, MaxMark=39.99, Grade="D", GPA=1.00 },
        new() { MinMark=0, MaxMark=32.99, Grade="F", GPA=0.00 }
    ];
}
