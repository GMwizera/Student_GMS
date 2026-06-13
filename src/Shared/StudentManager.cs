using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentGMS;

// This class holds all the student data and the things we can do with it.
// The grades are kept in a Dictionary: the KEY is the student's name and
// the VALUE is their grade. Both the console app and the desktop app use
// this same class, so the logic is written only once.
public class StudentManager
{
    // The required data structure: name -> grade.
    private readonly Dictionary<string, int> students = new();

    public StudentManager()
    {
        // A few sample students so the app isn't empty when you open it.
        // (Feel free to delete these three lines.)
        students["Alice"] = 88;
        students["Brian"] = 64;
        students["Chloe"] = 47;
    }

    // How many students we currently have.
    public int Count => students.Count;

    // 1. ADD a student. We throw an error if the input is bad or the
    //    student already exists; the apps catch it and show a message.
    public void AddStudent(string name, int grade)
    {
        name = (name ?? "").Trim();

        if (name == "")
            throw new ArgumentException("Name cannot be empty.");

        if (grade < 0 || grade > 100)
            throw new ArgumentException("Grade must be between 0 and 100.");

        if (students.ContainsKey(name))
            throw new ArgumentException($"Student \"{name}\" already exists.");

        students.Add(name, grade);
    }

    // 2. DISPLAY: get every student as a list of readable lines,
    //    e.g. "Alice : 88 (A)".
    public List<string> GetAllStudents()
    {
        List<string> lines = new();
        foreach (KeyValuePair<string, int> student in students)
        {
            GradeLevel level = GradeHelper.GetLevel(student.Value);
            lines.Add($"{student.Key} : {student.Value} ({level})");
        }
        return lines;
    }

    // 3. SEARCH: look for a name. Returns true and the grade if found.
    public bool TryFindGrade(string name, out int grade)
    {
        name = (name ?? "").Trim();
        return students.TryGetValue(name, out grade);
    }

    // 4. AVERAGE of all grades.
    public double GetAverage()
    {
        RequireStudents();
        return students.Values.Average();
    }

    // 5. HIGHEST grade (uses Max() on the dictionary's values).
    public int GetHighest()
    {
        RequireStudents();
        return students.Values.Max();
    }

    // 5. LOWEST grade (uses Min() on the dictionary's values).
    public int GetLowest()
    {
        RequireStudents();
        return students.Values.Min();
    }

    // Small helper so we don't repeat the "is it empty?" check.
    private void RequireStudents()
    {
        if (students.Count == 0)
            throw new InvalidOperationException("There are no students yet.");
    }
}
