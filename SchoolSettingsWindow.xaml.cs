using Microsoft.Win32;
using System.Windows;
using System.IO;
using System.Windows.Media.Imaging;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem;

public partial class SchoolSettingsWindow : Window
{
    public SchoolSettingsWindow()
    {
        InitializeComponent(); var s = SchoolSettingsService.Get();
        NameBnBox.Text=s.NameBn; NameEnBox.Text=s.NameEn; AddressBnBox.Text=s.AddressBn; AddressEnBox.Text=s.AddressEn;
        MobileBox.Text=s.Mobile; EmailBox.Text=s.Email; EiinBox.Text=s.Eiin; CodeBox.Text=s.SchoolCode; LogoPathBox.Text=s.LogoPath; ShowLogo();
    }
    private void BrowseLogo_Click(object sender, RoutedEventArgs e)
    {
        var d = new OpenFileDialog { Filter="Image files|*.png;*.jpg;*.jpeg;*.bmp" };
        if (d.ShowDialog()==true)
        {
            string folder = Path.Combine(Database.Folder, "School"); Directory.CreateDirectory(folder);
            string destination = Path.Combine(folder, "school_logo" + Path.GetExtension(d.FileName).ToLowerInvariant());
            File.Copy(d.FileName, destination, true); LogoPathBox.Text = destination; ShowLogo();
        }
    }
    private void ShowLogo()
    {
        try { if (File.Exists(LogoPathBox.Text)) { var image = new BitmapImage(); image.BeginInit(); image.UriSource = new Uri(LogoPathBox.Text); image.CacheOption = BitmapCacheOption.OnLoad; image.EndInit(); LogoPreview.Source = image; } else LogoPreview.Source = null; }
        catch { LogoPreview.Source = null; }
    }
    private void Save_Click(object sender, RoutedEventArgs e)
    {
        SchoolSettingsService.Save(new SchoolInfo { NameBn=NameBnBox.Text.Trim(), NameEn=NameEnBox.Text.Trim(), AddressBn=AddressBnBox.Text.Trim(), AddressEn=AddressEnBox.Text.Trim(), Mobile=MobileBox.Text.Trim(), Email=EmailBox.Text.Trim(), Eiin=EiinBox.Text.Trim(), SchoolCode=CodeBox.Text.Trim(), LogoPath=LogoPathBox.Text.Trim() });
        MessageBox.Show("বিদ্যালয়ের তথ্য সংরক্ষণ হয়েছে।", "সম্পন্ন", MessageBoxButton.OK, MessageBoxImage.Information); DialogResult=true;
    }
    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult=false;

    private void CreateBackup_Click(object sender, RoutedEventArgs e)
    {
        var d = new SaveFileDialog { Filter = "School Backup (*.zip)|*.zip", FileName = "School_Backup_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".zip" };
        if (d.ShowDialog() != true) return;
        try { BackupService.Create(d.FileName); MessageBox.Show("ব্যাকআপ তৈরি হয়েছে।", "সম্পন্ন", MessageBoxButton.OK, MessageBoxImage.Information); }
        catch (Exception ex) { MessageBox.Show("ব্যাকআপ তৈরি করা যায়নি: " + ex.Message); }
    }

    private void RestoreBackup_Click(object sender, RoutedEventArgs e)
    {
        var d = new OpenFileDialog { Filter = "School Backup (*.zip)|*.zip" };
        if (d.ShowDialog() != true) return;
        if (MessageBox.Show("বর্তমান ডেটার একটি নিরাপত্তা ব্যাকআপ তৈরি করে নির্বাচিত ব্যাকআপ Restore করা হবে। চালিয়ে যাবেন?", "Restore", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try { BackupService.Restore(d.FileName); MessageBox.Show("Restore সম্পন্ন হয়েছে। পরিবর্তন কার্যকর করতে সফটওয়্যার বন্ধ করে আবার চালু করুন।", "সম্পন্ন", MessageBoxButton.OK, MessageBoxImage.Information); }
        catch (Exception ex) { MessageBox.Show("Restore করা যায়নি: " + ex.Message); }
    }
}
