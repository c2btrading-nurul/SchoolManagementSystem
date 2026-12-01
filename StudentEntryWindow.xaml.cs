using System.Windows;
using System.Windows.Controls;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem;

public partial class StudentEntryWindow : Window
{
    public Student Student { get; private set; } = new();
    public StudentEntryWindow() => InitializeComponent();

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var name = NameBox.Text.Trim();
        var roll = RollBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(roll))
        {
            MessageBox.Show("শিক্ষার্থীর নাম ও রোল অবশ্যই দিতে হবে।");
            return;
        }
        Student = new Student
        {
            ClassName = (ClassBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "১ম",
            Section = SectionBox.Text.Trim(),
            Roll = roll,
            Name = name,
            SchoolName = SchoolBox.Text.Trim()
        };
        DialogResult = true;
    }
    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
