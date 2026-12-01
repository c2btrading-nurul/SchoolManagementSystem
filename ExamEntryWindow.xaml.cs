using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem;

public partial class ExamEntryWindow : Window
{
    private readonly ObservableCollection<GradeRule> _rules = new();
    public Exam Exam { get; private set; } = new();

    public ExamEntryWindow(Exam? existing = null)
    {
        InitializeComponent();
        RulesGrid.ItemsSource = _rules;
        if (existing is null)
        {
            YearBox.Text = DateTime.Now.Year.ToString();
            LoadDefaultRules();
        }
        else
        {
            Exam = new Exam
            {
                Id=existing.Id, ExamName=existing.ExamName, ExamYear=existing.ExamYear,
                ExamType=existing.ExamType, ClassName=existing.ClassName,
                GroupName=existing.GroupName, Section=existing.Section
            };
            ExamNameBox.Text = Exam.ExamName;
            YearBox.Text = Exam.ExamYear.ToString();
            SelectCombo(ExamTypeBox, Exam.ExamType);
            SelectCombo(ClassBox, Exam.ClassName);
            GroupBox.Text = Exam.GroupName;
            SectionBox.Text = Exam.Section;
            foreach (var rule in ExamService.GetGradeRules(existing.Id)) _rules.Add(rule);
        }
    }

    private static void SelectCombo(ComboBox combo, string value)
    {
        foreach (ComboBoxItem item in combo.Items)
            if (string.Equals(item.Content?.ToString(), value, StringComparison.OrdinalIgnoreCase))
            { combo.SelectedItem = item; return; }
    }

    private void LoadDefaultRules()
    {
        _rules.Clear();
        foreach (var rule in ExamService.DefaultBangladeshRules()) _rules.Add(rule);
    }

    private void DefaultRules_Click(object sender, RoutedEventArgs e) => LoadDefaultRules();
    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!int.TryParse(YearBox.Text.Trim(), out var year))
                throw new InvalidOperationException("পরীক্ষার সাল সঠিকভাবে লিখুন।");
            Exam.ExamName = ExamNameBox.Text.Trim();
            Exam.ExamYear = year;
            Exam.ExamType = (ExamTypeBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            Exam.ClassName = (ClassBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            Exam.GroupName = GroupBox.Text.Trim();
            Exam.Section = SectionBox.Text.Trim();

            RulesGrid.CommitEdit(DataGridEditingUnit.Cell, true);
            RulesGrid.CommitEdit(DataGridEditingUnit.Row, true);
            ExamService.Save(Exam, _rules);
            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "সংরক্ষণ করা যায়নি", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
