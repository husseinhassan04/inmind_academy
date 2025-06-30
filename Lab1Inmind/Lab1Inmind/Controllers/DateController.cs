using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Lab1Inmind.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DateController : ControllerBase
{
    [HttpGet("today")]
    public IActionResult GetDateByLanguage()
    {
        try
        {
            var languageHeader = Request.Headers["Accept-Language"].ToString();

            if (string.IsNullOrEmpty(languageHeader))
                languageHeader = "en-US";

            var culture = new CultureInfo(languageHeader);

            var formattedDate = DateTime.Now.ToString(culture);

            return Ok(new
            {
                Language = culture.Name,
                Date = formattedDate
            });
        }
        catch (CultureNotFoundException)
        {
            return BadRequest("Unsupported or invalid language code.");
        }
    }

}