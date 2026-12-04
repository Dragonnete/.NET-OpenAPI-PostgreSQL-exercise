using StudentApi.Models;

namespace StudentApi.Dtos;

public class TeacherCreate
{
    public required string Name { get; set; }
}

public record TeacherRead(int Id, string Name)
{
    public static TeacherRead From(Teacher t) => new(t.Id, t.Name);
}
