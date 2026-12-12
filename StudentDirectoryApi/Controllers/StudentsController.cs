using Microsoft.AspNetCore.Mvc;
using StudentDirectoryApi.Models;

namespace StudentDirectoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private static readonly List<Student> Students =
    [
        new() { Id = 1, Name = "Arun", Department = "CSE" },
        new() { Id = 2, Name = "Priya", Department = "IT" },
        new() { Id = 3, Name = "Kavin", Department = "ECE" }
    ];

    [HttpGet]
    public ActionResult<IEnumerable<Student>> GetAll() => Ok(Students);

    [HttpGet("{id:int}")]
    public ActionResult<Student> GetById(int id)
    {
        var student = Students.FirstOrDefault(item => item.Id == id);
        return student is null ? NotFound() : Ok(student);
    }

    [HttpPost]
    public ActionResult<Student> Create(Student student)
    {
        student.Id = Students.Count == 0 ? 1 : Students.Max(item => item.Id) + 1;
        Students.Add(student);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var student = Students.FirstOrDefault(item => item.Id == id);
        if (student is null)
            return NotFound();

        Students.Remove(student);
        return Ok(new { message = "Student deleted successfully." });
    }
}
