
using System;

class Program
{
    static void Main()
    {
        // Пример использования — можно переключать реализацию
        IStudentGrades system = new StudentGradesList(); // или StudentGradesArray / StudentGradesDict

        system.PassingGrade = 4.0;

        try
        {
            system.AddStudent("s001", "Alice");
            system.AddStudent("s002", "Bob");

            system.AddGrade("s001", 5);
            system.AddGrade("s001", 4);
            system.AddGrade("s001", 5);

            system.AddGrade("s002", 3);
            system.AddGrade("s002", 4);

            Console.WriteLine($"Alice avg: {system.GetAverageGrade("s001"):F2} → Scholarship: {system.HasScholarship("s001")}");
            Console.WriteLine($"Bob avg: {system.GetAverageGrade("s002"):F2} → Scholarship: {system.HasScholarship("s002")}");

            system.RetakeGrade("s002", 0, 5); // пересдача первой оценки
            Console.WriteLine($"After retake — Bob avg: {system.GetAverageGrade("s002"):F2} → Scholarship: {system.HasScholarship("s002")}");

            Console.WriteLine("Alice grades: [" + string.Join(", ", system.GetGrades("s001")) + "]");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}