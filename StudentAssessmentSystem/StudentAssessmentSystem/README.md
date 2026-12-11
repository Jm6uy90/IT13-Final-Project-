# Student Assessment System with Item Analysis (UI)

UI-only WinForms project (C#, .NET Framework 4.8). No database yet. Sample data comes from CSV files.

## How to open
1. Unzip.
2. Open `StudentAssessmentSystem.sln` in Visual Studio 2019 or 2022 (needs the ".NET desktop development" workload).
3. Press F5. Sign in with any username and password. Pick Teacher, Student, or Admin to see different menus.

## Folders
- `Forms/`   Login, Main window (sidebar), Create Test, Add Question dialogs
- `Pages/`   One page per menu item (Dashboard, Tests, Question Bank, Take a Test, Results, Item Analysis, Class Performance, Reports)
- `Helpers/Theme.cs`   Colors, fonts and styles. Change a color here and the whole app changes.
- `Data/`    Models, plus `SampleDataLoader` which reads the CSV files
- `SampleData/`   CSV files. Edit these to change what shows on screen. No data is hard-coded in the forms.

## Splitting the work (GitHub)
Each page is its own file, so teammates can work on different pages without merge conflicts.
Call `Theme.StyleButton(...)` and `Theme.StyleGrid(...)` on new controls so everything matches.

## Later (when the database is ready)
Replace the methods in `SampleDataLoader.cs` with database calls. The pages stay the same.
