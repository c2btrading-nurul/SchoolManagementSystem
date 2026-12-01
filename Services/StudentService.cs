using System.IO;
using Microsoft.Data.Sqlite;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services;

public static class SchoolSettingsService
{
    public static SchoolInfo Get()
    {
        var info = new SchoolInfo();
        using var c = new SqliteConnection(Database.ConnectionString); c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT [Key], [Value] FROM AppSettings WHERE [Key] LIKE 'school.%'";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var value = r.GetString(1);
            switch (r.GetString(0))
            {
                case "school.name.bn": info.NameBn = value; break;
                case "school.name.en": info.NameEn = value; break;
                case "school.address.bn": info.AddressBn = value; break;
                case "school.address.en": info.AddressEn = value; break;
                case "school.mobile": info.Mobile = value; break;
                case "school.email": info.Email = value; break;
                case "school.eiin": info.Eiin = value; break;
                case "school.code": info.SchoolCode = value; break;
                case "school.logo": info.LogoPath = value; break;
            }
        }
        return info;
    }

    public static void Save(SchoolInfo info)
    {
        using var c = new SqliteConnection(Database.ConnectionString); c.Open();
        using var tx = c.BeginTransaction();
        SaveValue(c, tx, "school.name.bn", info.NameBn); SaveValue(c, tx, "school.name.en", info.NameEn);
        SaveValue(c, tx, "school.address.bn", info.AddressBn); SaveValue(c, tx, "school.address.en", info.AddressEn);
        SaveValue(c, tx, "school.mobile", info.Mobile); SaveValue(c, tx, "school.email", info.Email);
        SaveValue(c, tx, "school.eiin", info.Eiin); SaveValue(c, tx, "school.code", info.SchoolCode);
        SaveValue(c, tx, "school.logo", info.LogoPath); tx.Commit();
    }

    public static bool GetEnglish()
    {
        using var c = new SqliteConnection(Database.ConnectionString); c.Open();
        using var cmd = c.CreateCommand(); cmd.CommandText = "SELECT [Value] FROM AppSettings WHERE [Key]='app.language'";
        return string.Equals(cmd.ExecuteScalar()?.ToString(), "en", StringComparison.OrdinalIgnoreCase);
    }

    public static void SetEnglish(bool english)
    {
        using var c = new SqliteConnection(Database.ConnectionString); c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "INSERT INTO AppSettings([Key],[Value]) VALUES('app.language',$v) ON CONFLICT([Key]) DO UPDATE SET [Value]=excluded.[Value]";
        cmd.Parameters.AddWithValue("$v", english ? "en" : "bn"); cmd.ExecuteNonQuery();
    }

    private static void SaveValue(SqliteConnection c, SqliteTransaction tx, string key, string value)
    {
        using var cmd = c.CreateCommand(); cmd.Transaction = tx;
        cmd.CommandText = "INSERT INTO AppSettings([Key],[Value]) VALUES($k,$v) ON CONFLICT([Key]) DO UPDATE SET [Value]=excluded.[Value]";
        cmd.Parameters.AddWithValue("$k", key); cmd.Parameters.AddWithValue("$v", value ?? ""); cmd.ExecuteNonQuery();
    }
}
