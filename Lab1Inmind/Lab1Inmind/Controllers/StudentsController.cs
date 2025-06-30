using Lab1Inmind.Models;
using Lab1Inmind.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab1Inmind.Controllers;


[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        try
        {
            var students = _studentService.GetAll();
            return Ok(students);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = "An error occurred.", Details = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById([FromRoute] int id)
    {
        try
        {
            var student = _studentService.GetById(id);
            return Ok(student);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = "An unexpected error occurred.", Details = ex.Message });
        }
    }

    [HttpGet("find/{value}")]
    public IActionResult GetBySimilarity([FromRoute] string value)
    {
        try
        {
            var students = _studentService.SearchByName(value);
            if (!students.Any())
                return NotFound(new { Message = $"No students found containing '{value}'." });

            return Ok(students);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = "An error occurred", Details = ex.Message });
        }
    }

    [HttpPost("edit")]
    public IActionResult ChangeName([FromBody] EditNameDTO req)
    {
        try
        {
            var updatedStudent = _studentService.ChangeName(req.Id, req.Name);
            return Ok(new
            {
                Message = "Student name updated successfully.",
                UpdatedStudent = updatedStudent
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = "Failed to update student name.", Details = ex.Message });
        }
    }

    [HttpDelete("delete/{id}")]
    public IActionResult DeleteStudent([FromRoute] int id)
    {
        try
        {
            var deletedStudent = _studentService.DeleteStudent(id);
            return Ok(new
            {
                Message = $"Student with ID {id} has been deleted.",
                DeletedStudent = deletedStudent
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = "An unexpected error occurred.", Details = ex.Message });
        }
    }

    [HttpPost("upload")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> UploadImage([FromForm] IFormFile file)
    {
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        Directory.CreateDirectory(uploadsFolder);

        var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var fileUrl = $"{Request.Scheme}://{Request.Host}/uploads/{fileName}";

        return Ok(new
        {
            Message = "Image uploaded successfully.",
            FileName = fileName,
            Url = fileUrl
        });
    }
}
