// StudentGradesList.cs
using System;
using System.Collections.Generic;
using System.Linq;

public class StudentGradesList : IStudentGrades
{
    private readonly List<Student> _students = new();
    private readonly List<List<int>> _grades = new();
    public double PassingGrade { get; set; } = 4.0;

    private int GetStudentIndex(string id)
    {
        for (int i = 0; i < _students.Count; i++)
        {
            if (_students[i].Id == id) return i;
        }
        throw new KeyNotFoundException($"Student with id '{id}' not found.");
    }

    public void AddStudent(string id, string name)
    {
        if (_students.Any(s => s.Id == id))
            throw new ArgumentException($"Student with id '{id}' already exists.");

        _students.Add(new Student(id, name));
        _grades.Add(new List<int>());
    }

    public void RemoveStudent(string id)
    {
        int index = GetStudentIndex(id);
        _students.RemoveAt(index);
        _grades.RemoveAt(index);
    }

    public void AddGrade(string id, int grade)
    {
        if (grade < 1 || grade > 5)
            throw new ArgumentOutOfRangeException(nameof(grade), "Grade must be between 1 and 5.");

        int index = GetStudentIndex(id);
        _grades[index].Add(grade);
    }

    public void RetakeGrade(string id, int gradeIndex, int newGrade)
    {
        if (newGrade < 1 || newGrade > 5)
            throw new ArgumentOutOfRangeException(nameof(newGrade), "Grade must be between 1 and 5.");

        int sIndex = GetStudentIndex(id);
        var grades = _grades[sIndex];

        if (gradeIndex < 0 || gradeIndex >= grades.Count)
            throw new IndexOutOfRangeException("Grade index is out of range.");

        grades[gradeIndex] = newGrade;
    }

    public double GetAverageGrade(string id)
    {
        var grades = GetGrades(id);
        if (grades.Count == 0) return 0;
        return grades.Average();
    }

    public bool HasScholarship(string id)
    {
        return GetAverageGrade(id) >= PassingGrade;
    }

    public IReadOnlyList<int> GetGrades(string id)
    {
        int index = GetStudentIndex(id);
        return _grades[index].ToList(); // копия
    }
}