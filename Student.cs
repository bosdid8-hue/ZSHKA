// Student.cs
public class Student
{
    public string Id { get; }
    public string Name { get; }

    public Student(string id, string name)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }
}