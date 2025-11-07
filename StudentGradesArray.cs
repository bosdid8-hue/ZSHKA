// StudentGradesArray.cs
using System;
using System.Linq;

public class StudentGradesArray : IStudentGrades
{
    private Student[] _students = new Student[0];
    private int[][] _grades = new int[0][]; // оценки по индексу студента
    public double PassingGrade { get; set; } = 4.0;

    private int GetStudentIndex(string id)
    {
        for (int i = 0; i < _students.Length; i++)
        {
            if (_students[i]?.Id == id) return i;
        }
        throw new KeyNotFoundException($"Student with id '{id}' not found.");
    }

    public void AddStudent(string id, string name)
    {
        if (_students.Any(s => s?.Id == id))
            throw new ArgumentException($"Student with id '{id}' already exists.");

        var newStudents = new Student[_students.Length + 1];
        var newGrades = new int[_grades.Length + 1][];

        Array.Copy(_students, newStudents, _students.Length);
        Array.Copy(_grades, newGrades, _grades.Length);

        newStudents[^1] = new Student(id, name);
        newGrades[^1] = new int[0];

        _students = newStudents;
        _grades = newGrades;
    }

    public void RemoveStudent(string id)
    {
        int index = GetStudentIndex(id);

        var newStudents = new Student[_students.Length - 1];
        var newGrades = new int[_grades.Length - 1][];

        Array.Copy(_students, 0, newStudents, 0, index);
        Array.Copy(_students, index + 1, newStudents, index, _students.Length - index - 1);

        Array.Copy(_grades, 0, newGrades, 0, index);
        Array.Copy(_grades, index + 1, newGrades, index, _grades.Length - index - 1);

        _students = newStudents;
        _grades = newGrades;
    }

    public void AddGrade(string id, int grade)
    {
        if (grade < 1 || grade > 5)
            throw new ArgumentOutOfRangeException(nameof(grade), "Grade must be between 1 and 5.");

        int index = GetStudentIndex(id);
        var oldGrades = _grades[index];
        var newGrades = new int[oldGrades.Length + 1];
        Array.Copy(oldGrades, newGrades, oldGrades.Length);
        newGrades[^1] = grade;
        _grades[index] = newGrades;
    }

    public void RetakeGrade(string id, int gradeIndex, int newGrade)
    {
        if (newGrade < 1 || newGrade > 5)
            throw new ArgumentOutOfRangeException(nameof(newGrade), "Grade must be between 1 and 5.");

        int sIndex = GetStudentIndex(id);
        var grades = _grades[sIndex];

        if (gradeIndex < 0 || gradeIndex >= grades.Length)
            throw new IndexOutOfRangeException("Grade index is out of range.");

        var newGrades = new int[grades.Length];
        Array.Copy(grades, newGrades, grades.Length);
        newGrades[gradeIndex] = newGrade;
        _grades[sIndex] = newGrades;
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
        return _grades[index].ToArray(); // копия!
    }
}