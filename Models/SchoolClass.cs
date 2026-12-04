namespace StudentApi.Models;

public class SchoolClass
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;

    public List<Student> Students { get; set; } = new();
}
