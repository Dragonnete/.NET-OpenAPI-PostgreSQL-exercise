using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Dtos;
using StudentApi.Models;

namespace StudentApi.Controllers;

[ApiController]
public class StudentsController(SchoolDbContext db) : ControllerBase
{
    [HttpPost("students")]
    public async Task<ActionResult<StudentRead>> Create(StudentCreate input)
    {
        if (!await db.Classes.AnyAsync(c => c.Id == input.ClassId))
            return NotFound(new { detail = "Class ID not found." });

        var student = new Student
        {
            Name = input.Name,
            Year = input.Year,
            Grade = input.Grade,
            ClassId = input.ClassId
        };

        db.Students.Add(student);
        await db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, StudentRead.From(student));
    }

    [HttpPost("students/{studentId:int}/friends/{friendId:int}")]
    public async Task<ActionResult<List<StudentRead>>> AddFriend(int studentId, int friendId)
    {
        var student = await db.Students.Include(s => s.Friends).FirstOrDefaultAsync(s => s.Id == studentId);
        var friend = await db.Students.Include(s => s.Friends).FirstOrDefaultAsync(s => s.Id == friendId);

        if (student is null)
            return NotFound(new { detail = "Student ID not found." });
        if (friend is null)
            return NotFound(new { detail = "Friend ID not found." });

        if (student.Id == friend.Id)
            return BadRequest(new { detail = "Student ID and Friend ID cannot match." });

        if (student.ClassId != friend.ClassId)
            return BadRequest(new { detail = "Student ID and Friend ID must be in same class." });

        if (student.Friends.Any(f => f.Id == friend.Id))
            return Conflict(new { detail = "Student already has this Friend." });

        student.Friends.Add(friend);
        friend.Friends.Add(student);

        await db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, student.Friends.Select(StudentRead.From).ToList());
    }

    [HttpGet("students/{studentId:int}")]
    public async Task<ActionResult<StudentRead>> GetById(int studentId)
    {
        var student = await db.Students.FindAsync(studentId);

        if (student is null)
            return NotFound(new { detail = "Student ID not found." });

        return StudentRead.From(student);
    }

    [HttpGet("students")]
    public async Task<List<StudentRead>> GetAll()
    {
        var students = await db.Students.ToListAsync();
        return students.Select(StudentRead.From).ToList();
    }

    [HttpGet("students/{studentId:int}/friends")]
    public async Task<ActionResult<List<StudentRead>>> GetFriends(int studentId)
    {
        var student = await db.Students.Include(s => s.Friends).FirstOrDefaultAsync(s => s.Id == studentId);

        if (student is null)
            return NotFound(new { detail = "Student ID doesn't exist." });

        return student.Friends.Select(StudentRead.From).ToList();
    }

    [HttpPatch("students/{studentId:int}")]
    public async Task<ActionResult<StudentRead>> Update(int studentId, StudentUpdate input)
    {
        var student = await db.Students.FindAsync(studentId);

        if (student is null)
            return NotFound(new { detail = "Student ID not found." });

        if (input.Name is not null)
            student.Name = input.Name;

        if (input.Year is not null)
            student.Year = input.Year.Value;

        if (input.Grade is not null)
            student.Grade = input.Grade.Value;

        await db.SaveChangesAsync();

        return StudentRead.From(student);
    }

    [HttpDelete("students/{studentId:int}")]
    public async Task<IActionResult> Delete(int studentId)
    {
        var student = await db.Students.FindAsync(studentId);

        if (student is null)
            return NotFound(new { detail = "Student not found in database." });

        db.Students.Remove(student);
        await db.SaveChangesAsync();

        return NoContent();
    }
}
