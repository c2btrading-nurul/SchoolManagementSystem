using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using ClosedXML.Excel;
using Microsoft.Win32;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem;

/// <summary>Class/subject setup, marks entry, result, marksheet and admit-card workspace.</summary>
public sealed class AcademicModuleWindow : Window
{
    private readonly string _page;
    private readonly bool _english;
    private readonly ComboBox _exam = new() { MinWidth = 300, Margin = new Thickness(5) };
    private readonly ComboBox _class = new() { MinWidth = 130, Margin = new Thickness(5) };
    private readonly ComboBox _subject = new() { MinWidth = 180, Margin = new Thickness(5) };
    private readonly DataGrid _grid = new() { AutoGenerateColumns = true, CanUserAddRows = false, IsReadOnly = false, Margin = new Thickness(5) };
    private readonly ObservableCollection<SubjectRecord> _subjects = new();
    private readonly ObservableCollection<AcademicRow> _rows = new();
    private bool _loadingSubjects;
    private readonly TextBox _subjectName = new() { MinWidth = 180, Margin = new Thickness(5) };
    private readonly TextBox _subjectCode = new() { Width = 90, Margin = new Thickness(5) };
    private readonly TextBox _group = new() { Width = 100, Margin = new Thickness(5) };
    private readonly TextBox _fullMark = new() { Width = 75, Text = "100", Margin = new Thickness(5) };
    private readonly TextBox _passMark = new() { Width = 75, Text = "33", Margin = new Thickness(5) };
    private readonly TextBox _date = new() { Width = 140, Margin = new Thickness(5) };
    private readonly TextBox _time = new() { Width = 140, Margin = new Thickness(5) };
    private readonly TextBox _room = new() { Width = 100, Margin = new Thickness(5) };
    private readonly TextBox _seat = new() { Width = 120, Margin = new Thickness(5) };
    private readonly TextBox _instructions = new() { MinWidth = 260, Margin = new Thickness(5) };

    private string T(string bn, string en) => _english ? en : bn;
    private List<Exam> Exams => ExamService.GetAll();
    private Exam? SelectedExam => _exam.SelectedItem as Exam;

    public AcademicModuleWindow(string page, bool english)
    {
        _page = page; _english = english;
        Title = T("একাডেমিক ব্যবস্থাপনা", "Academic Management") + " — " + TitleFor(page);
        Width = 1120; Height = 760; MinWidth = 900; MinHeight = 600;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = new SolidColorBrush(Color.FromRgb(244,247,251));
        Content = Build();
        LoadExams();
        if (page == "Classes") LoadSubjects();
        if (page == "Marks") LoadMarks();
        if (page == "Results" || page == "Marksheet") LoadResults();
        if (page == "AdmitCards") LoadAdmitInfo();
    }

    private string TitleFor(string p) => p switch {
        "Classes" => T("শ্রেণি ব্যবস্থাপনা", "Class Management"), "Marks" => T("নম্বর এন্ট্রি", "Marks Entry"),
        "Results" => T("ফলাফল", "Results"), "Marksheet" => T("মার্কশিট", "Marksheet"), _ => T("প্রবেশপত্র ব্যবস্থাপনা", "Admit Card Management")
    };

    private UIElement Build()
    {
        var root = new DockPanel { Margin = new Thickness(20) };
        var header = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0,0,0,12) };
        header.Children.Add(new TextBlock { Text = TitleFor(_page), FontSize = 24, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(Color.FromRgb(28,45,69)), VerticalAlignment = VerticalAlignment.Center });
        DockPanel.SetDock(header, Dock.Top); root.Children.Add(header);
        var filters = new WrapPanel { Margin = new Thickness(0,0,0,10), VerticalAlignment = VerticalAlignment.Center };
        if (_page != "Classes") { filters.Children.Add(new TextBlock { Text = T("পরীক্ষা:","Exam:"), VerticalAlignment=VerticalAlignment.Center }); _exam.SelectionChanged += (_,_) => OnExamChanged(); filters.Children.Add(_exam); }
        if (_page == "Classes") { filters.Children.Add(new TextBlock { Text=T("শ্রেণি:","Class:"),VerticalAlignment=VerticalAlignment.Center }); _class.ItemsSource=ClassNames();_class.SelectedIndex=0;filters.Children.Add(_class); }
        DockPanel.SetDock(filters,Dock.Top);root.Children.Add(filters);
        var actions = new WrapPanel { Margin = new Thickness(0,0,0,8) };
        if (_page == "Classes")
        {
            _subjectName.Width=220; _subjectName.ToolTip=T("বিষয়ের নাম","Subject name");_subjectCode.ToolTip=T("বিষয় কোড","Subject code");_group.ToolTip=T("গ্রুপ (ঐচ্ছিক)","Group (optional)");_fullMark.ToolTip=T("পূর্ণমান","Full mark");_passMark.ToolTip=T("পাস নম্বর","Pass mark");
            actions.Children.Add(_subjectName);actions.Children.Add(_subjectCode);actions.Children.Add(_group);actions.Children.Add(_fullMark);actions.Children.Add(_passMark);
            actions.Children.Add(MakeButton(T("বিষয় সংরক্ষণ","Save subject"),SaveSubject));actions.Children.Add(MakeButton(T("নির্বাচিত বিষয় মুছুন","Delete selected"),DeleteSubject));
        }
        else if (_page == "Marks")
        {
            _subject.SelectionChanged += (_,_) => { if (!_loadingSubjects) LoadMarksForSelectedSubject(); };actions.Children.Add(new TextBlock{Text=T("বিষয়:","Subject:"),VerticalAlignment=VerticalAlignment.Center});actions.Children.Add(_subject);
            actions.Children.Add(MakeButton(T("নম্বর সংরক্ষণ","Save marks"),SaveMarks));actions.Children.Add(MakeButton(T("Excel থেকে Import","Import Excel"),ImportMarks));actions.Children.Add(MakeButton(T("Excel Export","Export Excel"),ExportMarks));
        }
        else if (_page == "Results") actions.Children.Add(MakeButton(T("ফলাফল হিসাব ও রিফ্রেশ","Calculate / Refresh"),LoadResults));
        else if (_page == "Marksheet") actions.Children.Add(MakeButton(T("নির্বাচিত শিক্ষার্থীর মার্কশিট প্রিন্ট","Print selected marksheet"),PrintSelectedMarksheet));
        else if (_page == "AdmitCards")
        {
            foreach(var pair in new[]{(_date,T("পরীক্ষার তারিখ","Exam date")),(_time,T("সময়","Time")),(_room,T("কক্ষ","Room")),(_seat,T("আসন","Seat")),(_instructions,T("নির্দেশনা","Instructions"))}){pair.Item1.ToolTip=pair.Item2;actions.Children.Add(pair.Item1);}
            actions.Children.Add(MakeButton(T("তথ্য সংরক্ষণ","Save details"),SaveAdmitInfo));actions.Children.Add(MakeButton(T("প্রবেশপত্র প্রিন্ট","Print admit cards"),PrintAdmitCards));
        }
        DockPanel.SetDock(actions,Dock.Top);root.Children.Add(actions);
        _grid.ItemsSource = _page == "Classes" ? _subjects : _rows;
        if (_page == "Marks") { _grid.IsReadOnly=false; _grid.AutoGenerateColumns=false; _grid.Columns.Add(new DataGridTextColumn{Header=T("রোল","Roll"),Binding=new System.Windows.Data.Binding("Roll"),IsReadOnly=true});_grid.Columns.Add(new DataGridTextColumn{Header=T("শিক্ষার্থী","Student"),Binding=new System.Windows.Data.Binding("StudentName"),IsReadOnly=true});_grid.Columns.Add(new DataGridTextColumn{Header=T("নম্বর","Marks"),Binding=new System.Windows.Data.Binding("Marks"),Width=new DataGridLength(1,DataGridLengthUnitType.Star)});_grid.Columns.Add(new DataGridTextColumn{Header=T("পূর্ণমান","Full mark"),Binding=new System.Windows.Data.Binding("FullMark"),Width=100}); }
        var card = new Border { Background=Brushes.White,CornerRadius=new CornerRadius(10),Padding=new Thickness(10),Child=_grid };root.Children.Add(card);
        return root;
    }

    private static string[] ClassNames() => new[]{"১ম","২য়","৩য়","৪র্থ","৫ম","৬ষ্ঠ","৭ম","৮ম","৯ম","১০ম"};
    private Button MakeButton(string text,Action action){var b=new Button{Content=text,Padding=new Thickness(12,8,12,8),Margin=new Thickness(4),Background=new SolidColorBrush(Color.FromRgb(231,238,249)),Foreground=new SolidColorBrush(Color.FromRgb(36,87,167)),BorderThickness=new Thickness(0)};b.Click+=(_,_)=>{try{action();}catch(Exception ex){MessageBox.Show(ex.Message,T("ত্রুটি","Error"),MessageBoxButton.OK,MessageBoxImage.Warning);}};return b;}
    private void LoadExams(){_exam.ItemsSource=Exams;_exam.DisplayMemberPath="DisplayName";if(_exam.Items.Count>0)_exam.SelectedIndex=0;}
    private void OnExamChanged(){if(_page=="Marks")LoadMarks();if(_page=="Results"||_page=="Marksheet")LoadResults();if(_page=="AdmitCards")LoadAdmitInfo();}
    private void LoadSubjects(){_subjects.Clear();foreach(var x in AcademicService.GetSubjects(_class.SelectedItem?.ToString()??""))_subjects.Add(x);_grid.ItemsSource=_subjects;}
    private void SaveSubject(){var s=new SubjectRecord{ClassName=_class.SelectedItem?.ToString()??"",SubjectName=_subjectName.Text.Trim(),SubjectCode=_subjectCode.Text.Trim(),FullMark=double.Parse(_fullMark.Text),PassMark=double.Parse(_passMark.Text)};AcademicService.SaveSubject(s);_subjectName.Clear();_subjectCode.Clear();_group.Clear();LoadSubjects();}
    private void DeleteSubject(){if(_grid.SelectedItem is not SubjectRecord s)return;if(MessageBox.Show(T("নির্বাচিত বিষয় মুছবেন?","Delete selected subject?"),Title,MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;AcademicService.DeleteSubject(s.Id);LoadSubjects();}
    private void LoadMarks()
    {
        var exam=SelectedExam; if(exam==null)return;
        _loadingSubjects=true;
        var selectedName=(_subject.SelectedItem as SubjectRecord)?.SubjectName;
        var subs=AcademicService.GetSubjects(exam.ClassName,exam.GroupName);
        _subject.ItemsSource=subs; _subject.DisplayMemberPath="SubjectName";
        _subject.SelectedItem=subs.FirstOrDefault(x=>x.SubjectName==selectedName) ?? subs.FirstOrDefault();
        _loadingSubjects=false;
        LoadMarksForSelectedSubject();
    }
    private void LoadMarksForSelectedSubject()
    {
        _rows.Clear(); var exam=SelectedExam; var subject=_subject.SelectedItem as SubjectRecord;
        if(exam==null||subject==null){_grid.ItemsSource=_rows;return;}
        foreach(var row in AcademicService.GetMarks(exam.Id,subject.SubjectName)){row.SubjectName=subject.SubjectName;row.FullMark=subject.FullMark;_rows.Add(row);}
        _grid.ItemsSource=_rows;
    }
    private void SaveMarks(){var exam=SelectedExam??throw new InvalidOperationException(T("প্রথমে পরীক্ষা নির্বাচন করুন।","Select an exam first."));var subject=_subject.SelectedItem as SubjectRecord??throw new InvalidOperationException(T("বিষয় নির্বাচন করুন।","Select a subject."));_grid.CommitEdit(DataGridEditingUnit.Cell,true);_grid.CommitEdit(DataGridEditingUnit.Row,true);foreach(var row in _rows)AcademicService.SaveMark(exam.Id,row.StudentId,subject.SubjectName,row.Marks,row.FullMark);MessageBox.Show(T("নম্বর সংরক্ষণ হয়েছে।","Marks saved."));}
    private void ImportMarks(){var exam=SelectedExam??throw new InvalidOperationException(T("পরীক্ষা নির্বাচন করুন।","Select exam."));var sub=_subject.SelectedItem as SubjectRecord??throw new InvalidOperationException(T("বিষয় নির্বাচন করুন।","Select subject."));var d=new OpenFileDialog{Filter="Excel (*.xlsx)|*.xlsx"};if(d.ShowDialog()!=true)return;using var wb=new XLWorkbook(d.FileName);var ws=wb.Worksheet(1);int count=0;foreach(var r in ws.RowsUsed().Skip(1)){var roll=r.Cell(1).GetString().Trim();if(roll=="")continue;var student=StudentService.GetAll().FirstOrDefault(x=>x.ClassName==exam.ClassName&&x.Roll==roll);if(student==null)continue;var mark=r.Cell(2).GetDouble();AcademicService.SaveMark(exam.Id,student.Id,sub.SubjectName,mark,sub.FullMark);count++;}LoadMarks();MessageBox.Show(count+T(" জনের নম্বর Import হয়েছে।"," marks imported."));}
    private void ExportMarks(){var d=new SaveFileDialog{Filter="Excel (*.xlsx)|*.xlsx",FileName="Marks_Template.xlsx"};if(d.ShowDialog()!=true)return;using var wb=new XLWorkbook();var ws=wb.AddWorksheet("Marks");ws.Cell(1,1).Value="Roll";ws.Cell(1,2).Value="Marks";int i=2;foreach(var x in _rows){ws.Cell(i,1).Value=x.Roll;ws.Cell(i,2).Value=x.Marks;i++;}ws.Columns().AdjustToContents();wb.SaveAs(d.FileName);}
    private void LoadResults(){_rows.Clear();var exam=SelectedExam;if(exam==null)return;foreach(var x in AcademicService.GetResults(exam.Id))_rows.Add(x);_grid.ItemsSource=_rows;_grid.IsReadOnly=true;_grid.AutoGenerateColumns=true;}
    private void PrintSelectedMarksheet(){if(_grid.SelectedItem is not AcademicRow row)throw new InvalidOperationException(T("মার্কশিটের জন্য শিক্ষার্থী নির্বাচন করুন।","Select a student first."));var exam=SelectedExam??throw new InvalidOperationException("Exam missing");var student=StudentService.GetById(row.StudentId)??throw new InvalidOperationException("Student not found");var marks=AcademicService.GetMarks(exam.Id).Where(x=>x.StudentId==student.Id&&x.SubjectName!="").ToList();var body=$"<h1>{student.Name}</h1><p>{exam.DisplayName} | Roll: {student.Roll}</p><table border='1' cellspacing='0' cellpadding='8'><tr><th>Subject</th><th>Marks</th><th>Full Mark</th></tr>{string.Join("",marks.Select(x=>$"<tr><td>{x.SubjectName}</td><td>{x.Marks}</td><td>{x.FullMark}</td></tr>"))}</table><h3>Total: {row.Total} | Grade: {row.Grade} | GPA: {row.GPA:0.00} | Merit: {row.Merit}</h3>";PrintHtml(T("মার্কশিট","Marksheet"),body);}
    private void LoadAdmitInfo(){var e=SelectedExam;if(e==null)return;var a=AcademicService.GetAdmitInfo(e.Id);_date.Text=a.ExamDate;_time.Text=a.ExamTime;_room.Text=a.RoomNumber;_seat.Text=a.SeatInfo;_instructions.Text=a.Instructions;}
    private void SaveAdmitInfo(){var e=SelectedExam??throw new InvalidOperationException(T("পরীক্ষা নির্বাচন করুন।","Select exam."));AcademicService.SaveAdmitInfo(new AdmitCardInfo{ExamId=e.Id,ExamDate=_date.Text,ExamTime=_time.Text,RoomNumber=_room.Text,SeatInfo=_seat.Text,Instructions=_instructions.Text});MessageBox.Show(T("প্রবেশপত্রের তথ্য সংরক্ষণ হয়েছে।","Admit card details saved."));}
    private void PrintAdmitCards(){var e=SelectedExam??throw new InvalidOperationException(T("পরীক্ষা নির্বাচন করুন।","Select exam."));var info=AcademicService.GetAdmitInfo(e.Id);var students=StudentService.GetAll().Where(s=>s.ClassName==e.ClassName&&(e.GroupName==""||s.GroupName==e.GroupName)&&(e.Section==""||s.Section==e.Section)).OrderBy(s=>int.TryParse(s.Roll,out var n)?n:int.MaxValue).ToList();if(students.Count==0)throw new InvalidOperationException(T("কোনো শিক্ষার্থী পাওয়া যায়নি।","No students found."));string cards=string.Join("",students.Select(s=>$"<section class='card'><h2>{SchoolSettingsService.Get().NameBn}</h2><h3>{T("প্রবেশপত্র","ADMIT CARD")}</h3><p>{e.DisplayName}</p><p><b>{T("নাম","Name")}:</b> {s.NameBn} &nbsp; <b>{T("রোল","Roll")}:</b> {s.Roll}</p><p><b>{T("তারিখ","Date")}:</b> {info.ExamDate} &nbsp; <b>{T("সময়","Time")}:</b> {info.ExamTime}</p><p><b>{T("কক্ষ","Room")}:</b> {info.RoomNumber} &nbsp; <b>{T("আসন","Seat")}:</b> {info.SeatInfo}</p><p>{info.Instructions}</p><br/><p style='text-align:right;margin-top:45px'>____________________<br/>{T("প্রধান শিক্ষকের স্বাক্ষর","Head Teacher Signature")}</p></section>"));PrintHtml(T("প্রবেশপত্র","Admit Cards"),cards,".card{border:1px solid #333;padding:24px;margin:0 0 20px;page-break-inside:avoid;min-height:260px}.card:nth-child(2n){page-break-after:always}");}
    private void PrintHtml(string title,string body,string extra="")
    {
        var w=new Window{Title=title,Width=850,Height=700,Owner=this,WindowStartupLocation=WindowStartupLocation.CenterOwner};
        var browser=new WebBrowser();w.Content=browser;
        browser.LoadCompleted+=(_,_)=>{try{browser.InvokeScript("execScript",new object[]{"window.print();","JavaScript"});}catch{}};
        w.Loaded+=(_,_)=>browser.NavigateToString($"<html><head><meta charset='utf-8'><style>body{{font-family:Arial,'Nirmala UI';padding:30px}}{extra}</style></head><body>{body}</body></html>");
        w.ShowDialog();
    }
}
