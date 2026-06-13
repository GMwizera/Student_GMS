# Student Grade Management System (C#)

A simple program to manage student names and grades, written in C# on **.NET 10**.

It comes in two versions that share the **same logic**:

| Version | Project | How you use it |
|---------|---------|----------------|
| Console (menu) | `StudentGMS.ConsoleApp` | Type numbers to pick menu options |
| Desktop window | `StudentGMS.DesktopApp` | Type in boxes and click buttons (Avalonia) |

---

## What it does (the required features)

1. **Add a student** – stores a name and grade in a `Dictionary<string, int>`.
2. **Display all students** – lists everyone with their grade and letter level.
3. **Search for a student** – shows the grade, or a "not found" message.
4. **Average grade** – the average of all the grades.
5. **Highest & lowest** – uses `Max()` and `Min()` on the grades.
6. **Error handling** – catches problems like a duplicate name, a missing
   student, an empty name, or a grade that isn't a number / is out of range.

---

## How the code is organised

```
STUDENT_GMS/
├── StudentGMS.slnx
├── README.md
└── src/
    ├── Shared/                       # the logic, written once
    │   ├── StudentManager.cs         # the Dictionary + all the actions
    │   └── GradeLevel.cs             # an enum for A–F grade categories
    ├── StudentGMS.ConsoleApp/
    │   └── Program.cs                # the menu (keyboard)
    └── StudentGMS.DesktopApp/        # the on-screen window (Avalonia)
        ├── MainWindow.axaml          # what the window looks like
        └── MainWindow.axaml.cs       # what the buttons do
```

Both apps include the two files in `Shared/`, so the logic only exists once.

---

## How to run it

You need [.NET 10](https://dotnet.microsoft.com/download) (check with `dotnet --version`).

From the `STUDENT_GMS` folder:

**Console version**
```bash
dotnet run --project src/StudentGMS.ConsoleApp
```

**Desktop (window) version**
```bash
dotnet run --project src/StudentGMS.DesktopApp
```

The app starts with three sample students (Alice, Brian, Chloe). You can delete
those in `src/Shared/StudentManager.cs` if you want it to start empty.

---

## C# concepts used (from the assignment)

- **Data structures:** `Dictionary<string, int>` and `List<string>`.
- **Control flow:** `if/else`, `switch`, and a `while` loop for the menu.
- **Functions:** each feature is its own small method.
- **Enum:** `GradeLevel` (A–F) for grade categories.
- **Exception handling:** `try/catch` around actions that can fail.
