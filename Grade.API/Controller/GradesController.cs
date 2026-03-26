using Grade.Shared.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Grade.Shared.Models;

namespace Grade.API.Controller;

[ApiController]
[Route("api/[controller]")]
public class GradesController(IGradeCalculator calculator) : ControllerBase
{
    [HttpPost("calculate")]
    public ActionResult<Grades> CalculateGrade([FromBody] Grades request)
    {
        if (request.Percentage < 0 || request.Percentage > 100)
        {
            return BadRequest("Percentage must be between 0 and 100");
        }
        var result = new Grades()
        {
            Percentage = request.Percentage,
            LetterGrade = calculator.CalculateGrade(request.Percentage)
        };

        return Ok(result);
    }
}