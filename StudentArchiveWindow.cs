using System.Windows;
using System.Windows.Controls;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem;

public sealed class StudentArchiveWindow : Window
{
    private readonly DataGrid _archive = new() { AutoGenerateColumns=true, IsReadOnly=true, Margin=new Thickness(8) };
    private readonly DataGrid _deleted = new() { AutoGenerateColumns=true, IsReadOnly=true, Margin=new Thickness(8) };
    private readonly bool _english;
    public StudentArchiveWindow(bool english)
    {
        _english=english;Title=english?"Student Archive & Recycle Bin":"শিক্ষার্থী আর্কাইভ ও রিসাইকেল বিন";Width=950;Height=650;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        var tabs=new TabControl();var a=new DockPanel();var ab=new StackPanel{Orientation=Orientation.Horizontal};var restoreA=Btn(english?"Restore":"পুনরুদ্ধার",()=>{if(_archive.SelectedItem is Student s){StudentService.SetArchived(s.Id,false);Load();}});ab.Children.Add(restoreA);DockPanel.SetDock(ab,Dock.Top);a.Children.Add(ab);a.Children.Add(_archive);tabs.Items.Add(new TabItem{Header=english?"Archived":"আর্কাইভ",Content=a});
        var d=new DockPanel();var db=new StackPanel{Orientation=Orientation.Horizontal};db.Children.Add(Btn(english?"Restore":"পুনরুদ্ধার",()=>{if(_deleted.SelectedItem is Student s){StudentService.RestoreDeleted(s.Id);Load();}}));db.Children.Add(Btn(english?"Permanently delete":"স্থায়ীভাবে মুছুন",()=>{if(_deleted.SelectedItem is Student s&&MessageBox.Show(english?"Permanently delete this student? This cannot be undone.":"শিক্ষার্থীর তথ্য স্থায়ীভাবে মুছবেন? এটি আর ফেরত আনা যাবে না।",Title,MessageBoxButton.YesNo,MessageBoxImage.Warning)==MessageBoxResult.Yes){StudentService.PermanentlyDelete(s.Id);Load();}}));DockPanel.SetDock(db,Dock.Top);d.Children.Add(db);d.Children.Add(_deleted);tabs.Items.Add(new TabItem{Header=english?"Recycle Bin":"রিসাইকেল বিন",Content=d});Content=tabs;Load();
    }
    private Button Btn(string text,Action action){var b=new Button{Content=text,Padding=new Thickness(14,8,14,8),Margin=new Thickness(6)};b.Click+=(_,_)=>action();return b;}
    private void Load(){_archive.ItemsSource=StudentService.GetArchived();_deleted.ItemsSource=StudentService.GetDeleted();}
}
