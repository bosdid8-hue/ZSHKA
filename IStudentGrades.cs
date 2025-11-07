// IStudentGrades.cs
using System;
using System.Collections.Generic;

public interface IStudentGrades
{
    double PassingGrade { get; set; }

    void AddStudent(string id, string name);
    void RemoveStudent(string id);
    void AddGrade(string id, int grade);
    void RetakeGrade(string id, int gradeIndex, int newGrade);
    double GetAverageGrade(string id);
    bool HasScholarship(string id);
    IReadOnlyList<int> GetGrades(string id);
}