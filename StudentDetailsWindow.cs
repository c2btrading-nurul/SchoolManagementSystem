using System.IO;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace SchoolManagementSystem;

/// <summary>Read-only student profile with print, HTML export and edit actions.</summary>
public sealed class StudentDetailsWindow : Window
{
    private readonly Student _student;
    private readonly bool _english;
    private readonly Action _edit;

    public StudentDetailsWindow(Student student, bool english, Action edit)
    {
        _student = student;
        _english = english;
        _edit = edit;
        Title = english ? "Student profile" : "শিক্ষার্থীর বিস্তারিত তথ্য";
        Width = 820; Height = 760; MinWidth = 650; MinHeight = 600;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = System.Windows.Media.Brushes.White;

        var root = new DockPanel { Margin = new Thickness(24) };
        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = System.Windows.HorizontalAlignment.Right };
        var editButton = MakeButton(english ? "✎ Edit" : "✎ সংশোধন", () => { Close(); _edit(); });
        var exportButton = MakeButton(english ? "⬇ Download PDF" : "⬇ PDF ডাউনলোড", ExportPdf);
        var printButton = MakeButton(english ? "▣ A4 Admission Form" : "▣ A4 ভর্তি ফরম", PrintAdmissionForm);
        var closeButton = MakeButton(english ? "Close" : "বন্ধ", Close);
        actions.Children.Add(editButton); actions.Children.Add(exportButton); actions.Children.Add(printButton); actions.Children.Add(closeButton);
        DockPanel.SetDock(actions, Dock.Bottom); root.Children.Add(actions);

        var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var body = new StackPanel();
        body.Children.Add(new TextBlock { Text = SchoolTitle(), FontSize = 24, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 5) });
        body.Children.Add(new TextBlock { Text = english ? "STUDENT INFORMATION FORM" : "শিক্ষার্থীর তথ্য বিবরণী", FontSize = 18, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 18) });
        AddSection(body, english ? "Student information" : "শিক্ষার্থীর তথ্য");
        AddRow(body, english ? "Name (Bangla)" : "নাম (বাংলা)", _student.NameBn);
        AddRow(body, english ? "Name (English)" : "নাম (ইংরেজি)", _student.NameEn);
        AddRow(body, english ? "Class / Section / Roll" : "শ্রেণি / শাখা / রোল", $"{_student.ClassName} / {_student.Section} / {_student.Roll}");
        AddRow(body, english ? "Group" : "গ্রুপ", _student.GroupName);
        AddRow(body, english ? "Gender" : "লিঙ্গ", _student.Gender);
        AddRow(body, english ? "Blood group" : "রক্তের গ্রুপ", _student.BloodGroup);
        AddRow(body, english ? "Date of birth" : "জন্মতারিখ", _student.DateOfBirth);
        AddRow(body, english ? _student.BirthOrNidType : "পরিচয়পত্রের ধরন", _student.BirthOrNidNumber);
        AddSection(body, english ? "Guardian information" : "অভিভাবকের তথ্য");
        AddRow(body, english ? "Father" : "পিতার নাম", string.IsNullOrWhiteSpace(_student.FatherNameBn) ? _student.FatherNameEn : _student.FatherNameBn);
        AddRow(body, english ? "Mother" : "মাতার নাম", string.IsNullOrWhiteSpace(_student.MotherNameBn) ? _student.MotherNameEn : _student.MotherNameBn);
        AddRow(body, english ? "Father mobile" : "পিতার মোবাইল", _student.FatherMobile);
        AddRow(body, english ? "Mother mobile" : "মাতার মোবাইল", _student.MotherMobile);
        AddSection(body, english ? "Address & previous education" : "ঠিকানা ও পূর্ববর্তী শিক্ষা");
        AddRow(body, english ? "Address" : "ঠিকানা", english ? _student.AddressEn : _student.AddressBn);
        AddRow(body, english ? "Previous school" : "পূর্ববর্তী বিদ্যালয়", _student.PreviousSchool);
        AddRow(body, english ? "Previous class" : "পূর্ববর্তী শ্রেণি", _student.PreviousClass);
        AddRow(body, english ? "Previous result" : "পূর্ববর্তী ফলাফল", _student.PreviousResult);
        AddRow(body, english ? "Admission date" : "ভর্তির তারিখ", _student.AdmissionDate);
        body.Children.Add(new TextBlock { Text = english ? "Guardian signature: ____________________     Head teacher: ____________________" : "অভিভাবকের স্বাক্ষর: ____________________     প্রধান শিক্ষকের স্বাক্ষর: ____________________", Margin = new Thickness(0, 35, 0, 15), FontSize = 13 });
        scroll.Content = body; root.Children.Add(scroll); Content = root;
    }

    private string SchoolTitle()
    {
        var info = SchoolSettingsService.Get();
        return _english ? (string.IsNullOrWhiteSpace(info.NameEn) ? info.NameBn : info.NameEn) : (string.IsNullOrWhiteSpace(info.NameBn) ? info.NameEn : info.NameBn);
    }
    private static Button MakeButton(string text, Action action)
    {
        var b = new Button { Content = text, Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(4), MinWidth = 76 };
        b.Click += (_, _) => action(); return b;
    }
    private static void AddSection(Panel p, string title) => p.Children.Add(new TextBlock { Text = title, FontSize = 16, FontWeight = FontWeights.Bold, Foreground = System.Windows.Media.Brushes.SteelBlue, Margin = new Thickness(0, 16, 0, 7) });
    private static void AddRow(Panel p, string label, string value)
    {
        var grid = new Grid { Margin = new Thickness(0, 2, 0, 2) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(220) }); grid.ColumnDefinitions.Add(new ColumnDefinition());
        grid.Children.Add(new TextBlock { Text = label, FontWeight = FontWeights.SemiBold, Padding = new Thickness(5), TextWrapping = TextWrapping.Wrap });
        var v = new TextBlock { Text = string.IsNullOrWhiteSpace(value) ? "—" : value, Padding = new Thickness(5), TextWrapping = TextWrapping.Wrap }; Grid.SetColumn(v, 1); grid.Children.Add(v);
        p.Children.Add(new Border { BorderBrush = System.Windows.Media.Brushes.Gainsboro, BorderThickness = new Thickness(0, 0, 0, 1), Child = grid });
    }

    public void PrintAdmissionForm()
    {
        var info = SchoolSettingsService.Get();
        string E(string? value) => WebUtility.HtmlEncode(value ?? "—");
        string ImageData(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return "";
            var ext = Path.GetExtension(path).ToLowerInvariant();
            var mime = ext == ".png" ? "image/png" : ext == ".jpg" || ext == ".jpeg" ? "image/jpeg" : ext == ".bmp" ? "image/bmp" : "";
            return mime == "" ? "" : $"data:{mime};base64,{Convert.ToBase64String(File.ReadAllBytes(path))}";
        }
        var schoolName = _english ? (string.IsNullOrWhiteSpace(info.NameEn) ? info.NameBn : info.NameEn) : (string.IsNullOrWhiteSpace(info.NameBn) ? info.NameEn : info.NameBn);
        var address = _english ? info.AddressEn : info.AddressBn;
        var logo = ImageData(info.LogoPath); var photo = ImageData(_student.PhotoPath);
        string Row(string label, string? value) => $"<tr><th>{E(label)}</th><td>{E(value)}</td></tr>";
        var html = $$"""
<!doctype html><html lang='bn'><head><meta charset='utf-8'><title>Admission Form</title>
<style>
@page{size:A4;margin:13mm}body{font-family:'Nirmala UI',Arial,sans-serif;color:#111;font-size:12pt}.head{text-align:center;border-bottom:2px solid #222;padding-bottom:10px;position:relative;min-height:90px}.logo{position:absolute;left:0;top:0;width:78px;height:78px;object-fit:contain}h1{font-size:20pt;margin:4px}h2{font-size:15pt;margin:8px}.meta{font-size:10pt}.photo{float:right;width:105px;height:125px;object-fit:cover;border:1px solid #333;margin:0 0 10px 15px}table{border-collapse:collapse;width:100%;margin:8px 0 14px}td,th{border:1px solid #555;padding:7px;text-align:left}th{width:28%;background:#f1f3f5}.section{background:#e8edf5;padding:6px;font-weight:bold;margin-top:12px}.sign{display:flex;justify-content:space-between;margin-top:75px;text-align:center}.sign div{width:28%;border-top:1px solid #222;padding-top:6px}
</style></head><body>
<header class='head'>{{(logo == "" ? "" : $"<img class='logo' src='{logo}'>")}}<h1>{{E(schoolName)}}</h1><div>{{E(address)}}</div><div class='meta'>{{E(info.Mobile)}} &nbsp; {{E(info.Email)}} &nbsp; EIIN: {{E(info.Eiin)}} &nbsp; Code: {{E(info.SchoolCode)}}</div><h2>{{(_english ? "STUDENT ADMISSION FORM" : "শিক্ষার্থী ভর্তি ফরম")}}</h2></header>
{{(photo == "" ? "" : $"<img class='photo' src='{photo}'>")}}<div class='section'>{{(_english ? "Student Information" : "শিক্ষার্থীর তথ্য")}}</div><table>
{{Row(_english?"Name (Bangla)":"নাম (বাংলা)",_student.NameBn)}}{{Row(_english?"Name (English)":"নাম (ইংরেজি)",_student.NameEn)}}{{Row(_english?"Class / Group / Section / Roll":"শ্রেণি / বিভাগ / শাখা / রোল",$"{_student.ClassName} / {_student.GroupName} / {_student.Section} / {_student.Roll}")}}{{Row(_english?"Gender":"লিঙ্গ",_student.Gender)}}{{Row(_english?"Blood group":"রক্তের গ্রুপ",_student.BloodGroup)}}{{Row(_english?"Date of birth":"জন্মতারিখ",_student.DateOfBirth)}}{{Row(_student.BirthOrNidType,_student.BirthOrNidNumber)}}{{Row(_english?"Admission date":"ভর্তির তারিখ",_student.AdmissionDate)}}
</table><div class='section'>{{(_english ? "Parent / Guardian Information" : "পিতা-মাতা ও অভিভাবকের তথ্য")}}</div><table>
{{Row(_english?"Father's name":"পিতার নাম",_student.FatherNameBn+" "+_student.FatherNameEn)}}{{Row(_english?"Father mobile":"পিতার মোবাইল",_student.FatherMobile)}}{{Row(_english?"Mother's name":"মাতার নাম",_student.MotherNameBn+" "+_student.MotherNameEn)}}{{Row(_english?"Mother mobile":"মাতার মোবাইল",_student.MotherMobile)}}{{Row(_english?"Address":"ঠিকানা",_english?_student.AddressEn:_student.AddressBn)}}
</table><div class='section'>{{(_english ? "Previous Education" : "পূর্ববর্তী শিক্ষার তথ্য")}}</div><table>
{{Row(_english?"Previous school":"পূর্ববর্তী বিদ্যালয়",_student.PreviousSchool)}}{{Row(_english?"Previous class":"পূর্ববর্তী শ্রেণি",_student.PreviousClass)}}{{Row(_english?"Previous exam result":"পূর্ববর্তী পরীক্ষার ফলাফল",_student.PreviousResult)}}
</table><div class='sign'><div>{{(_english?"Parent / Guardian":"অভিভাবক")}}</div><div>{{(_english?"Class Teacher":"শ্রেণি শিক্ষক")}}</div><div>{{(_english?"Head Teacher":"প্রধান শিক্ষক")}}</div></div></body></html>
""";
        ShowPrintableHtml(_english ? "Student Admission Form" : "শিক্ষার্থী ভর্তি ফরম", html);
    }

    private void ShowPrintableHtml(string title, string html)
    {
        var window = new Window { Title = title, Width = 900, Height = 750, Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner };
        var browser = new WebBrowser(); window.Content = browser;
        browser.LoadCompleted += (_, _) => { try { browser.InvokeScript("execScript", new object[] { "window.print();", "JavaScript" }); } catch { } };
        window.Loaded += (_, _) => browser.NavigateToString(html);
        window.ShowDialog();
    }

    public void PrintProfile()
    {
        var dlg = new PrintDialog(); if (dlg.ShowDialog() == true) dlg.PrintVisual(Content as System.Windows.Media.Visual ?? this, Title);
    }
    public void ExportPdf()
    {
        var dlg = new SaveFileDialog
        {
            Filter = "PDF document (*.pdf)|*.pdf",
            DefaultExt = ".pdf",
            AddExtension = true,
            FileName = $"Student_{_student.Id}_{Safe(_student.Name)}.pdf"
        };
        if (dlg.ShowDialog() != true) return;

        try
        {
            QuestPDF.Settings.License = LicenseType.Community;
            var info = SchoolSettingsService.Get();
            string schoolName = _english
                ? (string.IsNullOrWhiteSpace(info.NameEn) ? info.NameBn : info.NameEn)
                : (string.IsNullOrWhiteSpace(info.NameBn) ? info.NameEn : info.NameBn);
            string address = _english ? info.AddressEn : info.AddressBn;
            string displayName = _english
                ? (string.IsNullOrWhiteSpace(_student.NameEn) ? _student.NameBn : _student.NameEn)
                : (string.IsNullOrWhiteSpace(_student.NameBn) ? _student.NameEn : _student.NameBn);

            Document.Create(document => document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(28);
                page.DefaultTextStyle(x => x.FontFamily("Nirmala UI").FontSize(10));
                page.Header().Column(header =>
                {
                    header.Item().AlignCenter().Text(schoolName).FontSize(19).Bold();
                    header.Item().AlignCenter().Text(address ?? "").FontSize(9);
                    header.Item().AlignCenter().Text($"{info.Mobile}   {info.Email}   EIIN: {info.Eiin}   Code: {info.SchoolCode}").FontSize(8);
                    header.Item().PaddingTop(8).LineHorizontal(1.5f);
                    header.Item().PaddingTop(7).AlignCenter().Text(_english ? "STUDENT INFORMATION" : "শিক্ষার্থীর তথ্য বিবরণী").FontSize(15).Bold();
                });
                page.Content().PaddingTop(12).Column(column =>
                {
                    if (!string.IsNullOrWhiteSpace(_student.PhotoPath) && File.Exists(_student.PhotoPath))
                        column.Item().AlignRight().Width(82).Height(98).Image(_student.PhotoPath).FitArea();
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns => { columns.RelativeColumn(1); columns.RelativeColumn(2); });
                        void Row(string label, string? value)
                        {
                            table.Cell().Border(0.5f).Background(Colors.Grey.Lighten3).Padding(5).Text(label).SemiBold();
                            table.Cell().Border(0.5f).Padding(5).Text(string.IsNullOrWhiteSpace(value) ? "—" : value);
                        }
                        void Section(string title)
                        {
                            table.Cell().ColumnSpan(2).Background(Colors.Blue.Lighten4).Padding(6).Text(title).Bold();
                        }
                        Section(_english ? "Student Information" : "শিক্ষার্থীর পরিচিতি");
                        Row(_english ? "Name" : "নাম", displayName);
                        Row(_english ? "Name (Bangla)" : "নাম (বাংলা)", _student.NameBn);
                        Row(_english ? "Name (English)" : "নাম (ইংরেজি)", _student.NameEn);
                        Row(_english ? "Class / Group / Section / Roll" : "শ্রেণি / বিভাগ / শাখা / রোল", $"{_student.ClassName} / {_student.GroupName} / {_student.Section} / {_student.Roll}");
                        Row(_english ? "Gender" : "লিঙ্গ", _student.Gender);
                        Row(_english ? "Blood group" : "রক্তের গ্রুপ", _student.BloodGroup);
                        Row(_english ? "Date of birth" : "জন্মতারিখ", _student.DateOfBirth);
                        Row(_english ? "Birth registration / NID" : "জন্ম নিবন্ধন / NID", $"{_student.BirthOrNidType}: {_student.BirthOrNidNumber}");
                        Row(_english ? "Admission date" : "ভর্তির তারিখ", _student.AdmissionDate);
                        Section(_english ? "Guardian Information" : "অভিভাবকের তথ্য");
                        Row(_english ? "Father" : "পিতার নাম", $"{_student.FatherNameBn} {_student.FatherNameEn}");
                        Row(_english ? "Father mobile" : "পিতার মোবাইল", _student.FatherMobile);
                        Row(_english ? "Mother" : "মাতার নাম", $"{_student.MotherNameBn} {_student.MotherNameEn}");
                        Row(_english ? "Mother mobile" : "মাতার মোবাইল", _student.MotherMobile);
                        Row(_english ? "Address" : "ঠিকানা", _english ? _student.AddressEn : _student.AddressBn);
                        Section(_english ? "Previous Education" : "পূর্ববর্তী শিক্ষার তথ্য");
                        Row(_english ? "Previous school" : "পূর্ববর্তী বিদ্যালয়", _student.PreviousSchool);
                        Row(_english ? "Previous class" : "পূর্ববর্তী শ্রেণি", _student.PreviousClass);
                        Row(_english ? "Previous result" : "পূর্ববর্তী ফলাফল", _student.PreviousResult);
                    });
                    column.Item().PaddingTop(55).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().Text(_english ? "Guardian Signature" : "অভিভাবকের স্বাক্ষর");
                        row.RelativeItem().AlignCenter().Text(_english ? "Class Teacher" : "শ্রেণি শিক্ষকের স্বাক্ষর");
                        row.RelativeItem().AlignCenter().Text(_english ? "Head Teacher" : "প্রধান শিক্ষকের স্বাক্ষর");
                    });
                });
                page.Footer().AlignCenter().Text(x => { x.Span(_english ? "Student Record • Page " : "শিক্ষার্থী রেকর্ড • পৃষ্ঠা "); x.CurrentPageNumber(); });
            })).GeneratePdf(dlg.FileName);

            MessageBox.Show(_english ? "Student information saved as PDF." : "শিক্ষার্থীর তথ্য PDF হিসেবে ডাউনলোড হয়েছে।", Title, MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show((_english ? "PDF could not be created: " : "PDF তৈরি করা যায়নি: ") + ex.Message, Title, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    private static string Safe(string s) => string.Concat(s.Where(char.IsLetterOrDigit)).Trim() is { Length: > 0 } x ? x : "student";
}
