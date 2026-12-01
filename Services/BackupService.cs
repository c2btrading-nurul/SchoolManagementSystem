using System.IO;
using System.IO.Compression;
using Microsoft.Data.Sqlite;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Services;

public static class BackupService
{
    public static void Create(string destination)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(destination))!);
        using (var c = new SqliteConnection(Database.ConnectionString)) { c.Open(); using var cmd=c.CreateCommand(); cmd.CommandText="PRAGMA wal_checkpoint(TRUNCATE)"; cmd.ExecuteNonQuery(); }
        if (File.Exists(destination)) File.Delete(destination);
        using var archive=ZipFile.Open(destination,ZipArchiveMode.Create);
        if(File.Exists(Database.DbPath)) archive.CreateEntryFromFile(Database.DbPath,"school.db",CompressionLevel.Optimal);
        foreach(var dirName in new[]{"StudentPhotos","School"})
        {
            var dir=Path.Combine(Database.Folder,dirName); if(!Directory.Exists(dir))continue;
            foreach(var file in Directory.GetFiles(dir,"*",SearchOption.AllDirectories))
            { var rel=Path.GetRelativePath(Database.Folder,file).Replace('\\','/'); archive.CreateEntryFromFile(file,rel,CompressionLevel.Optimal); }
        }
        archive.CreateEntry("backup-info.txt").Open().Dispose();
    }

    public static void Restore(string archivePath)
    {
        if(!File.Exists(archivePath))throw new FileNotFoundException("Backup file not found.");
        string temp=Path.Combine(Path.GetTempPath(),"SchoolManagementRestore_"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
        try
        {
            using(var zip=ZipFile.OpenRead(archivePath))
            {
                foreach(var entry in zip.Entries)
                {
                    var relative=entry.FullName.Replace('/',Path.DirectorySeparatorChar);
                    if(Path.IsPathRooted(relative)||relative.Split(Path.DirectorySeparatorChar).Any(x=>x==".."))throw new InvalidDataException("Invalid backup archive path.");
                    var target=Path.GetFullPath(Path.Combine(temp,relative)); if(!target.StartsWith(Path.GetFullPath(temp)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Invalid backup archive path.");
                    if(string.IsNullOrEmpty(entry.Name)){Directory.CreateDirectory(target);continue;}Directory.CreateDirectory(Path.GetDirectoryName(target)!);entry.ExtractToFile(target,true);
                }
            }
            var db=Path.Combine(temp,"school.db");if(!File.Exists(db))throw new InvalidDataException("Backup does not contain school.db.");
            var safety=Path.Combine(Database.Folder,"PreRestore_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".zip");Create(safety);
            foreach(var dirName in new[]{"StudentPhotos","School"}){var existing=Path.Combine(Database.Folder,dirName);if(Directory.Exists(existing))Directory.Delete(existing,true);var incoming=Path.Combine(temp,dirName);if(Directory.Exists(incoming))CopyDirectory(incoming,existing);}
            File.Copy(db,Database.DbPath,true);
            foreach(var suffix in new[]{"-wal","-shm"}){var side=Database.DbPath+suffix;if(File.Exists(side))File.Delete(side);}
        }
        finally{try{Directory.Delete(temp,true);}catch{}}
    }
    private static void CopyDirectory(string source,string destination){Directory.CreateDirectory(destination);foreach(var f in Directory.GetFiles(source))File.Copy(f,Path.Combine(destination,Path.GetFileName(f)),true);foreach(var d in Directory.GetDirectories(source))CopyDirectory(d,Path.Combine(destination,Path.GetFileName(d)));}
}
