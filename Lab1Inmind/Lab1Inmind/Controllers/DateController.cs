using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using Lab1Inmind.Services;

namespace Lab1Inmind.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DateController : ControllerBase
{
    IDateService _dateService;

    public DateController(IDateService dateService)
    {
        _dateService = dateService;
    }
    [HttpGet("today")]
    public IActionResult GetDateByLanguage()
    {
        try
        {
            string languageHeader = Request.Headers["Accept-Language"].ToString();
            var result = _dateService.GetDateByLanguage(languageHeader);
            return Ok(result);
        }
        catch (CultureNotFoundException)
        {
            Console.WriteLine("Invalid culture received.");
            return BadRequest("Unsupported or invalid language code.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = "Unexpected error", Details = ex.Message });
        }
    }
    

}