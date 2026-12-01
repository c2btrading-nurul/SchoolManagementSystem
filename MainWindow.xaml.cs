using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Microsoft.Win32;
using ClosedXML.Excel;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem;

public partial class MainWindow : Window
{
    private ObservableCollection<Student> _students = new();
    public MainWindow()
    {
        InitializeComponent();
        RefreshStudents();
        UpdateCount();
    }

    private void Navigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string page) return;
        DashboardPanel.Visibility = page == "Dashboard" ? Visibility.Visible : Visibility.Collapsed;
        StudentsPanel.Visibility = page == "Students" ? Visibility.Visible : Visibility.Collapsed;
        ExamsPanel.Visibility = page == "Exams" ? Visibility.Visible : Visibility.Collapsed;
        PlaceholderPanel.Visibility = page is "Dashboard" or "Students" or "Exams" ? Visibility.Collapsed : Visibility.Visible;
        PageTitle.Text = page switch
        {
            "Dashboard" => "Dashboard",
            "Students" => "শিক্ষার্থী / Students",
            "Classes" => "শ্রেণি ও বিষয় / Classes",
            "Exams" => "পরীক্ষা / Examinations",
            "Marks" => "নম্বর এন্ট্রি / Marks Entry",
            "Marksheet" => "মার্কশিট / Marksheet",
            "Results" => "ফলাফল / Results",
            _ => "সেটিংস / Settings"
        };
        PlaceholderTitle.Text = PageTitle.Text + " — পরবর্তী ধাপে যুক্ত হবে";
        if (page == "Students") RefreshStudents();
        if (page == "Exams") RefreshExams();
        if (page == "Settings")
        {
            var settings = new SchoolSettingsWindow { Owner = this };
            settings.ShowDialog();
        }
    }

    private void RefreshStudents()
    {
        _students = new ObservableCollection<Student>(StudentService.GetAll());
        StudentsGrid.ItemsSource = _students;
        ApplySearch();
        UpdateCount();
    }

    private void UpdateCount() => StudentCount.Text = StudentService.Count().ToString();

    private void RefreshExams()
    {
        ExamsGrid.ItemsSource = ExamService.GetAll();
    }

    private void AddExam_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ExamEntryWindow { Owner = this };
        if (dialog.ShowDialog() == true) RefreshExams();
    }

    private void EditExam_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is null) return;
        var id = Convert.ToInt32(button.Tag);
        var exam = ExamService.GetAll().FirstOrDefault(x => x.Id == id);
        if (exam is null) return;
        var dialog = new ExamEntryWindow(exam) { Owner = this };
        if (dialog.ShowDialog() == true) RefreshExams();
    }

    private void AddStudent_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new StudentEntryWindow { Owner = this };
        if (dialog.ShowDialog() == true)
        {
            try { StudentService.Save(dialog.Student); RefreshStudents(); }
            catch (Exception ex) { MessageBox.Show("শিক্ষার্থীর তথ্য সংরক্ষণ করা যায়নি।\n" + ex.Message, "ত্রুটি", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
    }

    private void EditStudent_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is null) return;
        var student = StudentService.GetById(Convert.ToInt32(button.Tag));
        if (student is null) return;
        var dialog = new StudentEntryWindow(student) { Owner = this };
        if (dialog.ShowDialog() == true)
        {
            try { StudentService.Save(dialog.Student); RefreshStudents(); }
            catch (Exception ex) { MessageBox.Show("তথ্য হালনাগাদ করা যায়নি।\n" + ex.Message, "ত্রুটি", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
    }

    private void StudentSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplySearch();

    private void ApplySearch()
    {
        if (StudentsGrid is null) return;
        var query = StudentSearch?.Text?.Trim() ?? "";
        var view = CollectionViewSource.GetDefaultView(_students);
        view.Filter = item => item is Student s &&
            (string.IsNullOrWhiteSpace(query) ||
             s.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             s.Roll.Contains(query, StringComparison.OrdinalIgnoreCase));
    }

    private void Import_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "Excel Workbook (*.xlsx)|*.xlsx" };
        if (dialog.ShowDialog() != true) return;
        try
        {
            var count = StudentService.ImportExcel(dialog.FileName);
            RefreshStudents();
            MessageBox.Show($"{count} জন শিক্ষার্থীর তথ্য Import হয়েছে।", "Import সম্পন্ন",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Excel Import করা যায়নি:\n" + ex.Message, "ত্রুটি",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Template_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = "Excel Workbook (*.xlsx)|*.xlsx", FileName = "Student_Import_Template.xlsx" };
        if (dialog.ShowDialog() != true) return;
        StudentService.CreateTemplate(dialog.FileName);
        MessageBox.Show("Excel Template তৈরি হয়েছে।", "সম্পন্ন");
    }

    private void LanguageBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Full UI localization will be implemented in the language-resource phase.
    }
}
