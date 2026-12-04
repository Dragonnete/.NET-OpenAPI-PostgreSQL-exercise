using StudentApi.Models;

namespace StudentApi.Dtos;

public class ClassCreate
{
    public required string Name { get; set; }
    public required int TeacherId { get; set; }
}

public record ClassRead(int Id, string Name, int TeacherId)
{
    public static ClassRead From(SchoolClass c) => new(c.Id, c.Name, c.TeacherId);
}
