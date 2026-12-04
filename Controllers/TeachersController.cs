using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Dtos;
using StudentApi.Models;

namespace StudentApi.Controllers;

[ApiController]
public class TeachersController(SchoolDbContext db) : ControllerBase
{
    [HttpPost("teacher")]
    public async Task<ActionResult<TeacherRead>> Create(TeacherCreate input)
    {
        var teacher = new Teacher { Name = input.Name };

        db.Teachers.Add(teacher);
        await db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, TeacherRead.From(teacher));
    }

    [HttpGet("teacher/{teacherId:int}/classes")]
    public async Task<ActionResult<ClassRead>> GetClass(int teacherId)
    {
        var teacher = await db.Teachers.Include(t => t.Class).FirstOrDefaultAsync(t => t.Id == teacherId);

        if (teacher is null)
            return NotFound(new { detail = "Teacher ID doesn't exist." });

        if (teacher.Class is null)
            return NotFound(new { detail = "Teacher has no class." });

        return ClassRead.From(teacher.Class);
    }
}
