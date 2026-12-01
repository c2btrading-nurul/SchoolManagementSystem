using System.IO;
using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services;

public static class StudentService
{
    public static int Count()
    {
        using var c = new SqliteConnection(Database.ConnectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Students";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static List<Student> GetAll()
    {
        var list = new List<Student>();
        using var c = new SqliteConnection(Database.ConnectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT Id, ClassName, Section, GroupName, Roll, Name, SchoolName FROM Students ORDER BY ClassName, Section, CAST(Roll AS INTEGER), Roll";
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Student { Id=r.GetInt32(0), ClassName=r.GetString(1), Section=r.GetString(2),
                GroupName=r.GetString(3), Roll=r.GetString(4), Name=r.GetString(5), SchoolName=r.GetString(6) });
        return list;
    }

    public static void Add(Student s)
    {
        using var c = new SqliteConnection(Database.ConnectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
        INSERT INTO Students(ClassName, Section, GroupName, Roll, Name, SchoolName)
        VALUES($class,$section,$group,$roll,$name,$school)
        """;
        cmd.Parameters.AddWithValue("$class", s.ClassName);
        cmd.Parameters.AddWithValue("$section", s.Section);
        cmd.Parameters.AddWithValue("$group", s.GroupName);
        cmd.Parameters.AddWithValue("$roll", s.Roll);
        cmd.Parameters.AddWithValue("$name", s.Name);
        cmd.Parameters.AddWithValue("$school", s.SchoolName);
        cmd.ExecuteNonQuery();
    }

    public static int ImportExcel(string path)
    {
        using var workbook = new XLWorkbook(path);
        var ws = workbook.Worksheet(1);
        var headerRow = ws.FirstRowUsed()?.RowNumber() ?? throw new InvalidDataException("Excel ফাইলটি খালি।");
        var headers = ws.Row(headerRow).CellsUsed().ToDictionary(
            cell => cell.GetString().Trim().ToLowerInvariant(), cell => cell.Address.ColumnNumber);
        int Find(params string[] names)
        {
            foreach (var n in names)
                if (headers.TryGetValue(n.ToLowerInvariant(), out var col)) return col;
            return 0;
        }
        var classCol = Find("class", "শ্রেণি", "শ্রেনি");
        var rollCol = Find("roll", "রোল");
        var nameCol = Find("name", "নাম");
        var sectionCol = Find("section", "সেকশন");
        var groupCol = Find("group", "গ্রুপ");
        var schoolCol = Find("school", "school name", "বিদ্যালয়ের নাম", "বিদ্যালয়ের নাম");
        if (classCol == 0 || rollCol == 0 || nameCol == 0)
            throw new InvalidDataException("প্রয়োজনীয় কলাম পাওয়া যায়নি। Class, Roll, Name কলাম থাকতে হবে।");

        int imported = 0;
        using var c = new SqliteConnection(Database.ConnectionString);
        c.Open();
        using var tx = c.BeginTransaction();
        for (int row = headerRow + 1; row <= (ws.LastRowUsed()?.RowNumber() ?? headerRow); row++)
        {
            var className = ws.Cell(row, classCol).GetFormattedString().Trim();
            var roll = ws.Cell(row, rollCol).GetFormattedString().Trim();
            var name = ws.Cell(row, nameCol).GetString().Trim();
            if (className == "" && roll == "" && name == "") continue;
            if (className == "" || roll == "" || name == "") continue;

            using var cmd = c.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = """
            INSERT INTO Students(ClassName, Section, GroupName, Roll, Name, SchoolName)
            VALUES($class,$section,$group,$roll,$name,$school)
            ON CONFLICT(ClassName, Section, Roll) DO UPDATE SET
                GroupName=excluded.GroupName, Name=excluded.Name, SchoolName=excluded.SchoolName
            """;
            cmd.Parameters.AddWithValue("$class", className);
            cmd.Parameters.AddWithValue("$section", sectionCol == 0 ? "" : ws.Cell(row, sectionCol).GetString().Trim());
            cmd.Parameters.AddWithValue("$group", groupCol == 0 ? "" : ws.Cell(row, groupCol).GetString().Trim());
            cmd.Parameters.AddWithValue("$roll", roll);
            cmd.Parameters.AddWithValue("$name", name);
            cmd.Parameters.AddWithValue("$school", schoolCol == 0 ? "" : ws.Cell(row, schoolCol).GetString().Trim());
            imported += cmd.ExecuteNonQuery();
        }
        tx.Commit();
        return imported;
    }

    public static void CreateTemplate(string path)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Students");
        string[] headers = ["Class", "Section", "Group", "Roll", "Name", "School Name"];
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightBlue;
        }
        ws.Cell(2, 1).Value = "৬ষ্ঠ";
        ws.Cell(2, 2).Value = "A";
        ws.Cell(2, 3).Value = "";
        ws.Cell(2, 4).Value = "1";
        ws.Cell(2, 5).Value = "শিক্ষার্থীর নাম";
        ws.Cell(2, 6).Value = "বিদ্যালয়ের নাম";
        ws.Columns().AdjustToContents();
        wb.SaveAs(path);
    }
}
