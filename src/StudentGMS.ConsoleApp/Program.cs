using System;
using System.Collections.Generic;
using StudentGMS;

// ---------------------------------------------------------------------------
// Student Grade Management System - Console version
// This is the keyboard, menu-driven version of the app.
// ---------------------------------------------------------------------------

// One shared manager that holds all the students.
StudentManager manager = new();

bool running = true;
while (running)
{
    ShowMenu();
    string choice = Console.ReadLine() ?? "";

    // Send the user's choice to the right action.
    switch (choice)
    {
        case "1": AddStudent(); break;
        case "2": DisplayAll(); break;
        case "3": Search(); break;
        case "4": ShowAverage(); break;
        case "5": ShowHighLow(); break;
        case "6": running = false; break;
        default:
            Console.WriteLine("Please type a number from 1 to 6.");
            break;
    }

    Console.WriteLine();
}

Console.WriteLine("Goodbye!");


// ---------- the menu ----------
void ShowMenu()
{
    Console.WriteLine("===== Student Grade Management =====");
    Console.WriteLine("1. Add a student");
    Console.WriteLine("2. Display all students");
    Console.WriteLine("3. Search for a student");
    Console.WriteLine("4. Show average grade");
    Console.WriteLine("5. Show highest and lowest grades");
    Console.WriteLine("6. Exit");
    Console.Write("Choose an option: ");
}

// ---------- 1. add ----------
void AddStudent()
{
    Console.Write("Enter name: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Enter grade (0-100): ");
    string gradeText = Console.ReadLine() ?? "";

    // Check the grade is really a number.
    if (!int.TryParse(gradeText, out int grade))
    {
        Console.WriteLine("That is not a valid number.");
        return;
    }

    // AddStudent can throw if the input is bad, so we catch it here.
    try
    {
        manager.AddStudent(name, grade);
        Console.WriteLine($"Added {name} with grade {grade}.");
    }
    catch (ArgumentException error)
    {
        Console.WriteLine(error.Message);
    }
}

// ---------- 2. display ----------
void DisplayAll()
{
    List<string> students = manager.GetAllStudents();

    if (students.Count == 0)
    {
        Console.WriteLine("No students yet.");
        return;
    }

    foreach (string line in students)
        Console.WriteLine(line);
}

// ---------- 3. search ----------
void Search()
{
    Console.Write("Enter name to search: ");
    string name = Console.ReadLine() ?? "";

    if (manager.TryFindGrade(name, out int grade))
        Console.WriteLine($"{name} has a grade of {grade} ({GradeHelper.GetLevel(grade)}).");
    else
        Console.WriteLine($"Student \"{name}\" was not found.");
}

// ---------- 4. average ----------
void ShowAverage()
{
    try
    {
        Console.WriteLine($"The average grade is {manager.GetAverage():F1}.");
    }
    catch (InvalidOperationException error)
    {
        Console.WriteLine(error.Message);
    }
}

// ---------- 5. highest and lowest ----------
void ShowHighLow()
{
    try
    {
        Console.WriteLine($"Highest grade: {manager.GetHighest()}");
        Console.WriteLine($"Lowest grade:  {manager.GetLowest()}");
    }
    catch (InvalidOperationException error)
    {
        Console.WriteLine(error.Message);
    }
}
