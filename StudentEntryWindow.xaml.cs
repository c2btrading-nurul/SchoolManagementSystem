using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem;

public partial class StudentEntryWindow : Window
{
    public Student Student { get; private set; } = new();
    private string _selectedPhoto = "";

    public StudentEntryWindow(Student? existing = null)
    {
        InitializeComponent();
        if (existing != null) LoadStudent(existing);
        else AdmissionDateBox.Text = DateTime.Today.ToString("yyyy-MM-dd");
    }

    private static string ComboText(ComboBox box) => (box.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
    private static void SetCombo(ComboBox box, string value)
    {
        foreach (ComboBoxItem item in box.Items) if ((item.Content?.ToString() ?? "") == value) { box.SelectedItem = item; return; }
    }

    private void LoadStudent(Student s)
    {
        Student = s; FormTitle.Text = "শিক্ষার্থীর তথ্য সম্পাদনা / Edit Student";
        NameBnBox.Text=string.IsNullOrWhiteSpace(s.NameBn)?s.Name:s.NameBn; NameEnBox.Text=s.NameEn; SetCombo(GenderBox,s.Gender); SetCombo(BloodBox,s.BloodGroup); DobBox.Text=s.DateOfBirth; BirthNidBox.Text=s.BirthOrNidNumber; SetCombo(BirthNidTypeBox,s.BirthOrNidType);
        SetCombo(ClassBox,s.ClassName); SetCombo(GroupBox,s.GroupName); SectionBox.Text=s.Section; RollBox.Text=s.Roll; FatherBnBox.Text=s.FatherNameBn; FatherEnBox.Text=s.FatherNameEn;
        MotherBnBox.Text=s.MotherNameBn; MotherEnBox.Text=s.MotherNameEn; FatherMobileBox.Text=s.FatherMobile; MotherMobileBox.Text=s.MotherMobile; AddressBnBox.Text=s.AddressBn; AddressEnBox.Text=s.AddressEn;
        PreviousSchoolBox.Text=s.PreviousSchool; PreviousClassBox.Text=s.PreviousClass; PreviousResultBox.Text=s.PreviousResult; AdmissionDateBox.Text=s.AdmissionDate; _selectedPhoto=s.PhotoPath; ShowPhoto();
    }

    private void ChoosePhoto_Click(object sender, RoutedEventArgs e)
    {
        var d=new OpenFileDialog { Filter="ছবি (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp" };
        if(d.ShowDialog()!=true) return; _selectedPhoto=d.FileName; ShowPhoto();
    }
    private void ShowPhoto()
    {
        try { if(File.Exists(_selectedPhoto)) { var image=new BitmapImage(); image.BeginInit(); image.UriSource=new Uri(_selectedPhoto); image.CacheOption=BitmapCacheOption.OnLoad; image.EndInit(); PhotoPreview.Source=image; } } catch { PhotoPreview.Source=null; }
    }

    private string StorePhoto()
    {
        if(string.IsNullOrWhiteSpace(_selectedPhoto)||!File.Exists(_selectedPhoto)) return Student.PhotoPath;
        string folder=Path.Combine(Database.Folder,"StudentPhotos"); Directory.CreateDirectory(folder);
        string ext=Path.GetExtension(_selectedPhoto); string name=$"student_{(Student.Id==0?Guid.NewGuid().ToString("N"):Student.Id.ToString())}{ext}"; string dest=Path.Combine(folder,name);
        if(!Path.GetFullPath(_selectedPhoto).Equals(Path.GetFullPath(dest),StringComparison.OrdinalIgnoreCase)) File.Copy(_selectedPhoto,dest,true);
        return dest;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string bn=NameBnBox.Text.Trim(), en=NameEnBox.Text.Trim(), roll=RollBox.Text.Trim();
        if(string.IsNullOrWhiteSpace(bn)&&string.IsNullOrWhiteSpace(en)) { MessageBox.Show("বাংলা অথবা ইংরেজি নাম দিতে হবে।"); return; }
        if(string.IsNullOrWhiteSpace(roll)) { MessageBox.Show("শিক্ষার্থীর রোল দিতে হবে।"); return; }
        if(!string.IsNullOrWhiteSpace(DobBox.Text)&&!DateTime.TryParse(DobBox.Text,out _)) { MessageBox.Show("জন্মতারিখ YYYY-MM-DD ফরম্যাটে লিখুন।"); return; }
        Student = new Student { Id=Student.Id, ClassName=ComboText(ClassBox), Section=SectionBox.Text.Trim(), GroupName=ComboText(GroupBox), Roll=roll, Name=string.IsNullOrWhiteSpace(bn)?en:bn, NameBn=bn, NameEn=en, Gender=ComboText(GenderBox), BloodGroup=ComboText(BloodBox), DateOfBirth=DobBox.Text.Trim(), BirthOrNidType=ComboText(BirthNidTypeBox), BirthOrNidNumber=BirthNidBox.Text.Trim(), FatherNameBn=FatherBnBox.Text.Trim(), FatherNameEn=FatherEnBox.Text.Trim(), MotherNameBn=MotherBnBox.Text.Trim(), MotherNameEn=MotherEnBox.Text.Trim(), FatherMobile=FatherMobileBox.Text.Trim(), MotherMobile=MotherMobileBox.Text.Trim(), AddressBn=AddressBnBox.Text.Trim(), AddressEn=AddressEnBox.Text.Trim(), PreviousSchool=PreviousSchoolBox.Text.Trim(), PreviousClass=PreviousClassBox.Text.Trim(), PreviousResult=PreviousResultBox.Text.Trim(), AdmissionDate=AdmissionDateBox.Text.Trim(), PhotoPath=StorePhoto() };
        DialogResult=true;
    }
    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult=false;
}
