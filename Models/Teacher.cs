namespace StudentApi.Models;

public class Teacher
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public SchoolClass? Class { get; set; }
}
