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
            NameBn TEXT NOT NULL DEFAULT '', NameEn TEXT NOT NULL DEFAULT '',
            Gender TEXT NOT NULL DEFAULT '', BloodGroup TEXT NOT NULL DEFAULT '', DateOfBirth TEXT NOT NULL DEFAULT '',
            BirthOrNidType TEXT NOT NULL DEFAULT 'জন্ম নিবন্ধন', BirthOrNidNumber TEXT NOT NULL DEFAULT '', FatherNameBn TEXT NOT NULL DEFAULT '', FatherNameEn TEXT NOT NULL DEFAULT '',
            MotherNameBn TEXT NOT NULL DEFAULT '', MotherNameEn TEXT NOT NULL DEFAULT '',
            AddressBn TEXT NOT NULL DEFAULT '', AddressEn TEXT NOT NULL DEFAULT '',
            FatherMobile TEXT NOT NULL DEFAULT '', MotherMobile TEXT NOT NULL DEFAULT '',
            PreviousSchool TEXT NOT NULL DEFAULT '', PreviousClass TEXT NOT NULL DEFAULT '', PreviousResult TEXT NOT NULL DEFAULT '',
            AdmissionDate TEXT NOT NULL DEFAULT '', PhotoPath TEXT NOT NULL DEFAULT '',
            IsArchived INTEGER NOT NULL DEFAULT 0, IsDeleted INTEGER NOT NULL DEFAULT 0,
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
        CREATE TABLE IF NOT EXISTS ClassSubjects (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ClassName TEXT NOT NULL,
            GroupName TEXT NOT NULL DEFAULT '',
            SubjectName TEXT NOT NULL,
            SubjectCode TEXT NOT NULL DEFAULT '',
            FullMark REAL NOT NULL DEFAULT 100,
            PassMark REAL NOT NULL DEFAULT 33,
            IsOptional INTEGER NOT NULL DEFAULT 0,
            UNIQUE(ClassName, GroupName, SubjectName)
        );
        CREATE TABLE IF NOT EXISTS ExamMarks (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ExamId INTEGER NOT NULL,
            StudentId INTEGER NOT NULL,
            SubjectName TEXT NOT NULL,
            Marks REAL NOT NULL,
            FullMark REAL NOT NULL DEFAULT 100,
            UNIQUE(ExamId, StudentId, SubjectName),
            FOREIGN KEY(ExamId) REFERENCES Exams(Id) ON DELETE CASCADE,
            FOREIGN KEY(StudentId) REFERENCES Students(Id) ON DELETE CASCADE
        );
        CREATE TABLE IF NOT EXISTS AdmitCardDetails (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ExamId INTEGER NOT NULL UNIQUE,
            ExamDate TEXT NOT NULL DEFAULT '',
            ExamTime TEXT NOT NULL DEFAULT '',
            RoomNumber TEXT NOT NULL DEFAULT '',
            SeatInfo TEXT NOT NULL DEFAULT '',
            Instructions TEXT NOT NULL DEFAULT '',
            FOREIGN KEY(ExamId) REFERENCES Exams(Id) ON DELETE CASCADE
        );
        """;
        command.ExecuteNonQuery();
        // Additive migrations keep existing student and exam records intact.
        EnsureColumn(connection, "Students", "NameBn", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "NameEn", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "Gender", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "BloodGroup", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "DateOfBirth", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "BirthOrNidType", "TEXT NOT NULL DEFAULT 'জন্ম নিবন্ধন'");
        EnsureColumn(connection, "Students", "BirthOrNidNumber", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "FatherNameBn", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "FatherNameEn", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "MotherNameBn", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "MotherNameEn", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "AddressBn", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "AddressEn", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "FatherMobile", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "MotherMobile", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "PreviousSchool", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "PreviousClass", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "PreviousResult", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "AdmissionDate", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "PhotoPath", "TEXT NOT NULL DEFAULT ''");
        EnsureColumn(connection, "Students", "IsArchived", "INTEGER NOT NULL DEFAULT 0");
        EnsureColumn(connection, "Students", "IsDeleted", "INTEGER NOT NULL DEFAULT 0");
    }

    private static void EnsureColumn(SqliteConnection connection, string table, string column, string definition)
    {
        using var check = connection.CreateCommand();
        check.CommandText = $"PRAGMA table_info({table})";
        using var reader = check.ExecuteReader();
        while (reader.Read()) if (reader.GetString(1).Equals(column, StringComparison.OrdinalIgnoreCase)) return;
        reader.Close();
        using var alter = connection.CreateCommand();
        alter.CommandText = $"ALTER TABLE {table} ADD COLUMN {column} {definition}";
        alter.ExecuteNonQuery();
    }
}
