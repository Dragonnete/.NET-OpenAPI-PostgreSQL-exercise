using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Dtos;
using StudentApi.Models;

namespace StudentApi.Controllers;

[ApiController]
public class ClassesController(SchoolDbContext db) : ControllerBase
{
    [HttpPost("classes")]
    public async Task<ActionResult<ClassRead>> Create(ClassCreate input)
    {
        if (!await db.Teachers.AnyAsync(t => t.Id == input.TeacherId))
            return NotFound(new { detail = "Teacher ID not found." });

        if (await db.Classes.AnyAsync(c => c.TeacherId == input.TeacherId))
            return Conflict(new { detail = "Teacher already has a class." });

        var schoolClass = new SchoolClass
        {
            Name = input.Name,
            TeacherId = input.TeacherId
        };

        db.Classes.Add(schoolClass);
        await db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, ClassRead.From(schoolClass));
    }

    [HttpGet("class/{classId:int}/students")]
    public async Task<ActionResult<List<StudentRead>>> GetStudents(int classId)
    {
        var schoolClass = await db.Classes.Include(c => c.Students).FirstOrDefaultAsync(c => c.Id == classId);

        if (schoolClass is null)
            return NotFound(new { detail = "Class ID doesn't exist." });

        return schoolClass.Students.Select(StudentRead.From).ToList();
    }
}
