# School Management System (Windows)

প্রাথমিক WPF desktop project foundation for an offline school management application.

## Requirements
- Windows 10/11
- Visual Studio 2022 or later with .NET desktop development workload
- .NET 10 SDK

## Run
1. Extract the ZIP.
2. Open `SchoolManagementSystem.csproj` in Visual Studio.
3. Restore NuGet packages.
4. Press F5.

## Included in this starter
- WPF desktop shell with modern sidebar/dashboard
- Local SQLite database initialization
- Manual student entry
- Student list and search
- Excel student import (`.xlsx`)
- Excel import template generation
- Examination creation by name, year, type and class
- Optional exam-specific group and section
- Separate editable grading scale for every exam record
- Default Bangladesh GPA grading scale, editable per exam

## Excel columns
Required: `Class`, `Roll`, `Name`
Optional: `Section`, `Group`, `School Name`

Bangla header equivalents are also accepted for Class, Roll, Name, Section, Group and School Name.

## Database location
`%LOCALAPPDATA%\\SchoolManagementSystem\\school.db`

## Development notes
This is the first development foundation, not the finished product. Subject configuration, full marks/pass marks, marks entry/import, GPA calculation, merit ranking, admit cards, PDF marksheets and tabulation sheets, full bilingual resources, backup/restore, validation reports and the final installer are planned for subsequent phases.

## Examination grading
Each examination record is stored independently by exam name, year, class, optional group and optional section. Its grade rules are stored in a separate `ExamGradeRules` table linked to that exam. Editing one exam's grading rules does not overwrite another exam's rules. A default Bangladesh GPA scale is provided as an editable starting point.


## Build and test using GitHub Actions
1. Create a new GitHub repository for this school management project.
2. Upload the contents of this project, including the `.github/workflows/windows-build.yml` file, to the repository's `main` branch.
3. Open the repository's **Actions** tab.
4. Select **Build Windows Desktop App** and wait for the workflow to finish.
5. Open the successful workflow run and download the `SchoolManagementSystem-Windows-x64` artifact.
6. Extract the artifact ZIP on a Windows 10/11 x64 computer and run `SchoolManagementSystem.exe`.

The workflow publishes a self-contained Windows x64 build, so the target computer does not need the .NET Desktop Runtime installed. This workflow builds the current starter application; it does not yet create a signed MSI/setup installer.
