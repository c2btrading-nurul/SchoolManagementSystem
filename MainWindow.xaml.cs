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
    private string _activePage = "Dashboard";
    private bool _english;

    public MainWindow()
    {
        InitializeComponent();
        _english = SchoolSettingsService.GetEnglish();
        ApplyLanguage();
        RefreshStudents(); UpdateCount();
        SetActiveNavigation("Dashboard");
    }

    private void Navigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string page) return;
        _activePage = page;
        DashboardPanel.Visibility = page == "Dashboard" ? Visibility.Visible : Visibility.Collapsed;
        StudentsPanel.Visibility = page == "Students" ? Visibility.Visible : Visibility.Collapsed;
        ExamsPanel.Visibility = page == "Exams" ? Visibility.Visible : Visibility.Collapsed;
        PlaceholderPanel.Visibility = page is "Dashboard" or "Students" or "Exams" ? Visibility.Collapsed : Visibility.Visible;
        SetActiveNavigation(page);
        PageTitle.Text = PageName(page);
        PlaceholderTitle.Text = PageName(page) + (_english ? " — module is not implemented yet" : " — এই মডিউলটি এখনো সম্পূর্ণ হয়নি");
        if (page == "Students") RefreshStudents();
        if (page == "Exams") RefreshExams();
        if (page == "Settings")
        {
            var settings = new SchoolSettingsWindow { Owner = this };
            if (settings.ShowDialog() == true) ApplyLanguage();
        }
        else if (page is "Classes" or "AdmitCards" or "Marks" or "Results" or "Marksheet")
        {
            // Open the actual module window instead of leaving the navigation item on a placeholder.
            var module = new AcademicModuleWindow(page, _english) { Owner = this };
            module.ShowDialog();
        }
    }

    private string PageName(string page) => page switch
    {
        "Dashboard" => _english ? "Dashboard" : "ড্যাশবোর্ড",
        "Students" => _english ? "Student Management" : "শিক্ষার্থী ব্যবস্থাপনা",
        "Classes" => _english ? "Class Management" : "শ্রেণি ব্যবস্থাপনা",
        "Exams" => _english ? "Examination Management" : "পরীক্ষা ব্যবস্থাপনা",
        "AdmitCards" => _english ? "Admit Card Management" : "প্রবেশপত্র ব্যবস্থাপনা",
        "Marks" => _english ? "Marks Entry" : "নম্বর এন্ট্রি",
        "Results" => _english ? "Results" : "ফলাফল",
        "Marksheet" => _english ? "Marksheet" : "মার্কশিট",
        _ => _english ? "Settings" : "সেটিংস"
    };

    private void SetActiveNavigation(string page)
    {
        foreach (var b in FindVisualChildren<Button>(this).Where(x => x.Tag is string))
        {
            bool active = (string)b.Tag == page;
            b.Background = active ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(43,71,113)) : System.Windows.Media.Brushes.Transparent;
            b.Foreground = System.Windows.Media.Brushes.White;
        }
    }

    private static IEnumerable<T> FindVisualChildren<T>(DependencyObject dep) where T : DependencyObject
    {
        if (dep == null) yield break;
        for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(dep); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(dep, i);
            if (child is T t) yield return t;
            foreach (var nested in FindVisualChildren<T>(child)) yield return nested;
        }
    }

    private void LanguageToggle_Click(object sender, RoutedEventArgs e)
    {
        _english = !_english; SchoolSettingsService.SetEnglish(_english); ApplyLanguage();
        PageTitle.Text = PageName(_activePage);
        if (_activePage == "Students") RefreshStudents();
    }

    private void ApplyLanguage()
    {
        LanguageToggle.Content = _english ? "বাংলা" : "English";
        foreach (var b in FindVisualChildren<Button>(this))
        {
            if (b.Tag is not string tag) continue;
            b.Content = tag switch
            {
                "Dashboard" => "▦   " + PageName(tag), "Students" => "♙   " + PageName(tag),
                "Classes" => "▤   " + PageName(tag), "Exams" => "▣   " + PageName(tag),
                "AdmitCards" => "▧   " + PageName(tag), "Marks" => "▧   " + PageName(tag),
                "Marksheet" => "▤   " + PageName(tag), "Results" => "🏆   " + PageName(tag),
                "Settings" => "⚙   " + PageName(tag), _ => b.Content
            };
        }
        PageSubtitle.Text = _english ? "Integrated school management" : "বিদ্যালয়ের একীভূত ব্যবস্থাপনা";
    }

    private void RefreshStudents()
    {
        _students = new ObservableCollection<Student>(StudentService.GetAll());
        StudentsGrid.ItemsSource = _students; ApplySearch(); UpdateCount();
    }
    private void UpdateCount() => StudentCount.Text = StudentService.Count().ToString();
    private void RefreshExams() => ExamsGrid.ItemsSource = ExamService.GetAll();

    private void AddExam_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ExamEntryWindow { Owner = this }; if (dialog.ShowDialog() == true) RefreshExams();
    }
    private void EditExam_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is null) return;
        var exam = ExamService.GetAll().FirstOrDefault(x => x.Id == Convert.ToInt32(button.Tag)); if (exam is null) return;
        var dialog = new ExamEntryWindow(exam) { Owner = this }; if (dialog.ShowDialog() == true) RefreshExams();
    }
    private void AddStudent_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new StudentEntryWindow { Owner = this };
        if (dialog.ShowDialog() == true) try { StudentService.Save(dialog.Student); RefreshStudents(); }
        catch (Exception ex) { MessageBox.Show((_english ? "Could not save student.\n" : "শিক্ষার্থীর তথ্য সংরক্ষণ করা যায়নি।\n") + ex.Message); }
    }
    private void EditStudent_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is null) return;
        EditStudentById(Convert.ToInt32(button.Tag));
    }
    private void EditStudentById(int id)
    {
        var student = StudentService.GetById(id); if (student is null) return;
        var dialog = new StudentEntryWindow(student) { Owner = this };
        if (dialog.ShowDialog() == true) try { StudentService.Save(dialog.Student); RefreshStudents(); }
        catch (Exception ex) { MessageBox.Show((_english ? "Could not update student.\n" : "তথ্য হালনাগাদ করা যায়নি।\n") + ex.Message); }
    }
    private Student? GetStudentFromSender(object sender) => sender is Button b && b.Tag != null ? StudentService.GetById(Convert.ToInt32(b.Tag)) : null;
    private void ViewStudent_Click(object sender, RoutedEventArgs e)
    {
        var s = GetStudentFromSender(sender); if (s is null) return;
        new StudentDetailsWindow(s, _english, () => EditStudentById(s.Id)) { Owner = this }.ShowDialog();
    }
    private void DownloadStudent_Click(object sender, RoutedEventArgs e)
    {
        var s = GetStudentFromSender(sender); if (s is null) return;
        var window = new StudentDetailsWindow(s, _english, () => EditStudentById(s.Id)) { Owner = this };
        window.ExportHtml();
    }
    private void PrintStudent_Click(object sender, RoutedEventArgs e)
    {
        var s = GetStudentFromSender(sender); if (s is null) return;
        var w = new StudentDetailsWindow(s, _english, () => EditStudentById(s.Id)) { Owner = this }; w.PrintProfile();
    }
    private void StudentSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplySearch();
    private void ApplySearch()
    {
        if (StudentsGrid is null) return;
        var query = StudentSearch?.Text?.Trim() ?? "";
        var view = CollectionViewSource.GetDefaultView(_students);
        view.Filter = item => item is Student s && (string.IsNullOrWhiteSpace(query) || s.Name.Contains(query, StringComparison.OrdinalIgnoreCase) || s.NameEn.Contains(query, StringComparison.OrdinalIgnoreCase) || s.Roll.Contains(query, StringComparison.OrdinalIgnoreCase));
    }
    private void Import_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "Excel Workbook (*.xlsx)|*.xlsx" }; if (dialog.ShowDialog() != true) return;
        try { var count = StudentService.ImportExcel(dialog.FileName); RefreshStudents(); MessageBox.Show($"{count} " + (_english ? "students imported." : "জন শিক্ষার্থীর তথ্য Import হয়েছে।")); }
        catch (Exception ex) { MessageBox.Show((_english ? "Excel import failed:\n" : "Excel Import করা যায়নি:\n") + ex.Message); }
    }
    private void Template_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = "Excel Workbook (*.xlsx)|*.xlsx", FileName = "Student_Import_Template.xlsx" }; if (dialog.ShowDialog() != true) return;
        StudentService.CreateTemplate(dialog.FileName); MessageBox.Show(_english ? "Excel template created." : "Excel Template তৈরি হয়েছে।");
    }

    private void StudentArchive_Click(object sender, RoutedEventArgs e)
    {
        new StudentArchiveWindow(_english) { Owner = this }.ShowDialog();
        RefreshStudents();
    }

    private void ArchiveStudent_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button b || b.Tag is null) return;
        int id = Convert.ToInt32(b.Tag);
        if (MessageBox.Show(_english ? "Move this student to archive?" : "শিক্ষার্থীকে আর্কাইভে পাঠাবেন?", Title, MessageBoxButton.YesNo) == MessageBoxResult.Yes)
        { StudentService.SetArchived(id, true); RefreshStudents(); }
    }

    private void DeleteStudent_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button b || b.Tag is null) return;
        int id = Convert.ToInt32(b.Tag);
        if (MessageBox.Show(_english ? "Move this student to Recycle Bin?" : "শিক্ষার্থীকে রিসাইকেল বিনে পাঠাবেন?", Title, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        { StudentService.SoftDelete(id); RefreshStudents(); }
    }
}
