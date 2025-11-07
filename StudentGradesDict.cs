
using System;
using System.Collections.Generic;
using System.Linq;

public class StudentGradesDict : IStudentGrades
{
    private readonly Dictionary<string, (Student Student, List<int> Grades)> _data = new();
    public double PassingGrade { get; set; } = 4.0;

    private (Student Student, List<int> Grades) GetEntry(string id)
    {
        if (!_data.TryGetValue(id, out var entry))
            throw new KeyNotFoundException($"Student with id '{id}' not found.");
        return entry;
    }

    public void AddStudent(string id, string name)
    {
        if (_data.ContainsKey(id))
            throw new ArgumentException($"Student with id '{id}' already exists.");

        _data[id] = (new Student(id, name), new List<int>());
    }

    public void RemoveStudent(string id)
    {
        if (!_data.Remove(id))
            throw new KeyNotFoundException($"Student with id '{id}' not found.");
    }

    public void AddGrade(string id, int grade)
    {
        if (grade < 1 || grade > 5)
            throw new ArgumentOutOfRangeException(nameof(grade), "Grade must be between 1 and 5.");

        var entry = GetEntry(id);
        entry.Grades.Add(grade);
    }

    public void RetakeGrade(string id, int gradeIndex, int newGrade)
    {
        if (newGrade < 1 || newGrade > 5)
            throw new ArgumentOutOfRangeException(nameof(newGrade), "Grade must be between 1 and 5.");

        var entry = GetEntry(id);
        var grades = entry.Grades;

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
        return GetEntry(id).Grades.ToList(); // копия
    }
}