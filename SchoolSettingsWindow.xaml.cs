using Microsoft.Win32;
using System.Windows;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem;

public partial class SchoolSettingsWindow : Window
{
    public SchoolSettingsWindow()
    {
        InitializeComponent(); var s = SchoolSettingsService.Get();
        NameBnBox.Text=s.NameBn; NameEnBox.Text=s.NameEn; AddressBnBox.Text=s.AddressBn; AddressEnBox.Text=s.AddressEn;
        MobileBox.Text=s.Mobile; EmailBox.Text=s.Email; EiinBox.Text=s.Eiin; CodeBox.Text=s.SchoolCode; LogoPathBox.Text=s.LogoPath;
    }
    private void BrowseLogo_Click(object sender, RoutedEventArgs e)
    {
        var d = new OpenFileDialog { Filter="Image files|*.png;*.jpg;*.jpeg;*.bmp" };
        if (d.ShowDialog()==true) LogoPathBox.Text=d.FileName;
    }
    private void Save_Click(object sender, RoutedEventArgs e)
    {
        SchoolSettingsService.Save(new SchoolInfo { NameBn=NameBnBox.Text.Trim(), NameEn=NameEnBox.Text.Trim(), AddressBn=AddressBnBox.Text.Trim(), AddressEn=AddressEnBox.Text.Trim(), Mobile=MobileBox.Text.Trim(), Email=EmailBox.Text.Trim(), Eiin=EiinBox.Text.Trim(), SchoolCode=CodeBox.Text.Trim(), LogoPath=LogoPathBox.Text.Trim() });
        MessageBox.Show("বিদ্যালয়ের তথ্য সংরক্ষণ হয়েছে।", "সম্পন্ন", MessageBoxButton.OK, MessageBoxImage.Information); DialogResult=true;
    }
    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult=false;
}
