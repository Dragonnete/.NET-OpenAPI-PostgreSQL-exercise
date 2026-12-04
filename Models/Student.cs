namespace StudentApi.Models;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Year { get; set; }
    public double Grade { get; set; }

    public int ClassId { get; set; }
    public SchoolClass Class { get; set; } = null!;

    public List<Student> Friends { get; set; } = new();
}
