using System.ComponentModel.DataAnnotations;
using StudentApi.Models;

namespace StudentApi.Dtos;

public class StudentCreate
{
    [StringLength(10)]
    public required string Name { get; set; }

    public required int Year { get; set; }

    [Range(2.0, 10.0)]
    public required double Grade { get; set; }

    public required int ClassId { get; set; }
}

public record StudentRead(int Id, string Name, int Year, double Grade, int ClassId)
{
    public static StudentRead From(Student s) =>
        new(s.Id, s.Name, s.Year, s.Grade, s.ClassId);
}

public class StudentUpdate
{
    [StringLength(10)]
    public string? Name { get; set; }

    public int? Year { get; set; }

    [Range(2.0, 10.0)]
    public double? Grade { get; set; }
}
