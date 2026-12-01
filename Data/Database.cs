using System.IO;
using Microsoft.Data.Sqlite;

namespace SchoolManagementSystem.Data;

public static class Database
{
    public static string Folder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SchoolManagementSystem");
    public static string DbPath => Path.Combine(Folder, "school.db");
    public static string ConnectionString => $"Data Source={DbPath}";

    public static void Initialize()
    {
        Directory.CreateDirectory(Folder);
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
        PRAGMA journal_mode=WAL;
        PRAGMA foreign_keys=ON;
        CREATE TABLE IF NOT EXISTS Students (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ClassName TEXT NOT NULL,
            Section TEXT NOT NULL DEFAULT '',
            GroupName TEXT NOT NULL DEFAULT '',
            Roll TEXT NOT NULL,
            Name TEXT NOT NULL,
            SchoolName TEXT NOT NULL DEFAULT '',
            CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            UNIQUE(ClassName, Section, Roll)
        );
        CREATE TABLE IF NOT EXISTS AppSettings (
            [Key] TEXT PRIMARY KEY,
            [Value] TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS Exams (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ExamName TEXT NOT NULL,
            ExamYear INTEGER NOT NULL,
            ExamType TEXT NOT NULL DEFAULT '',
            ClassName TEXT NOT NULL,
            GroupName TEXT NOT NULL DEFAULT '',
            Section TEXT NOT NULL DEFAULT '',
            CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            UNIQUE(ExamName, ExamYear, ClassName, GroupName, Section)
        );
        CREATE TABLE IF NOT EXISTS ExamGradeRules (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ExamId INTEGER NOT NULL,
            MinMark REAL NOT NULL,
            MaxMark REAL NOT NULL,
            Grade TEXT NOT NULL,
            GPA REAL NOT NULL,
            FOREIGN KEY(ExamId) REFERENCES Exams(Id) ON DELETE CASCADE,
            UNIQUE(ExamId, Grade)
        );
        """;
        command.ExecuteNonQuery();
    }
}
