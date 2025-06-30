using Lab1Inmind.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab1Inmind.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController: ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(DataStore.Students);
    }

    [HttpGet("{id}")]
    public IActionResult GetById([FromRoute]int id)
    {
        var student = DataStore.Students.Find(x => x.Id == id);
        if (student != null)
        {
            
            return Ok(student);
        }
        return NotFound();
        
    }

    [HttpGet("find/{value}")]
    public IActionResult GetBySimilarity([FromRoute] string value)
    {
        var students = DataStore.Students
            .Where(x => x.Name.Contains(value, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (!students.Any())
            return NotFound();

        return Ok(students);
    }

    [HttpPost("edit/{id}")]
    public IActionResult ChangeName([FromRoute] int id, [FromBody] string name)
    {
        var student = DataStore.Students.Find(x => x.Id == id);
        if (student == null)
        {
            return NotFound(new { Message = $"Student with ID {id} not found." });
        }

        student.Name = name;

        return Ok(new
        {
            Message = "Student name updated successfully.",
            UpdatedStudent = student
        });
    }

    [HttpDelete("delete/{id}")]
    public IActionResult DeleteStudent([FromRoute] int id)
    {
        var student = DataStore.Students.Find(x => x.Id == id);
        if (student == null)
        {
            return NotFound(new { Message = $"Student with ID {id} not found." });
        }

        DataStore.Students.Remove(student);

        return Ok(new
        {
            Message = $"Student with ID {id} has been deleted.",
            DeletedStudent = student
        });
    }



}