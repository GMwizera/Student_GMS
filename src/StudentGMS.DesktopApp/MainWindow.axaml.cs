using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using StudentGMS;

namespace StudentGMS.DesktopApp;

// This is the on-screen (window) version of the app. It uses the SAME
// StudentManager class as the console app. Each button calls one method.
public partial class MainWindow : Window
{
    private readonly StudentManager manager = new();

    public MainWindow()
    {
        InitializeComponent();
        ShowAllStudents();              // fill the list when the window opens
    }

    // ----- Add button -----
    private void OnAdd(object? sender, RoutedEventArgs e)
    {
        // Check the grade is a real number first.
        if (!int.TryParse(GradeBox.Text, out int grade))
        {
            Message.Text = "Grade must be a number.";
            return;
        }

        // AddStudent can throw if the input is bad; we catch it and show why.
        try
        {
            manager.AddStudent(NameBox.Text ?? "", grade);
            Message.Text = $"Added {NameBox.Text}.";
            NameBox.Text = "";
            GradeBox.Text = "";
            ShowAllStudents();
        }
        catch (ArgumentException error)
        {
            Message.Text = error.Message;
        }
    }

    // ----- Show all button -----
    private void OnShowAll(object? sender, RoutedEventArgs e)
    {
        ShowAllStudents();
        Message.Text = $"Showing {manager.Count} student(s).";
    }

    // ----- Search button -----
    private void OnSearch(object? sender, RoutedEventArgs e)
    {
        string name = NameBox.Text ?? "";

        if (manager.TryFindGrade(name, out int grade))
            Message.Text = $"{name}: grade {grade} ({GradeHelper.GetLevel(grade)}).";
        else
            Message.Text = $"Student \"{name}\" was not found.";
    }

    // ----- Average button -----
    private void OnAverage(object? sender, RoutedEventArgs e)
    {
        try
        {
            Message.Text = $"Average grade: {manager.GetAverage():F1}";
        }
        catch (InvalidOperationException error)
        {
            Message.Text = error.Message;
        }
    }

    // ----- Highest / Lowest button -----
    private void OnHighLow(object? sender, RoutedEventArgs e)
    {
        try
        {
            Message.Text = $"Highest: {manager.GetHighest()}   Lowest: {manager.GetLowest()}";
        }
        catch (InvalidOperationException error)
        {
            Message.Text = error.Message;
        }
    }

    // Helper: refill the list box with every student.
    private void ShowAllStudents()
    {
        StudentList.ItemsSource = manager.GetAllStudents();
    }
}
