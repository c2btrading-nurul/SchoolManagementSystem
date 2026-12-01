using System.IO;
using Microsoft.Data.Sqlite;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Services;

/// <summary>Creates one automatic local backup per day. It never requires internet access.</summary>
public static class LocalAutoBackupService
{
    private static readonly object Gate = new();
    private static Timer? _timer;
    private static int _running;

    public static void Start()
    {
        lock (Gate)
        {
            if (_timer != null) return;
            // Check shortly after startup, then once every six hours. The date guard ensures one backup per day.
            _timer = new Timer(_ => TryDailyBackup(), null, TimeSpan.FromSeconds(20), TimeSpan.FromHours(6));
        }
    }

    public static string DefaultFolder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "SchoolManagementSystemBackups");

    private static void TryDailyBackup()
    {
        if (Interlocked.Exchange(ref _running, 1) != 0) return;
        try
        {
            using var c = new SqliteConnection(Database.ConnectionString); c.Open();
            using var read = c.CreateCommand(); read.CommandText = "SELECT [Value] FROM AppSettings WHERE [Key]='backup.last_auto_date'";
            var last = read.ExecuteScalar()?.ToString();
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            if (last == today) return;

            Directory.CreateDirectory(DefaultFolder);
            var target = Path.Combine(DefaultFolder, "School_AutoBackup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".zip");
            BackupService.Create(target);
            using var write = c.CreateCommand();
            write.CommandText = "INSERT INTO AppSettings([Key],[Value]) VALUES('backup.last_auto_date',$v) ON CONFLICT([Key]) DO UPDATE SET [Value]=excluded.[Value]";
            write.Parameters.AddWithValue("$v", today); write.ExecuteNonQuery();

            // Keep the newest 30 automatic archives; never touch manually created backups.
            foreach (var old in Directory.GetFiles(DefaultFolder, "School_AutoBackup_*.zip").OrderByDescending(File.GetCreationTimeUtc).Skip(30))
                try { File.Delete(old); } catch { }
        }
        catch
        {
            // Automatic backup failure must not prevent the school application from starting or running.
        }
        finally { Interlocked.Exchange(ref _running, 0); }
    }
}
