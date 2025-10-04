using Microsoft.AspNetCore.Mvc;

namespace FormData.Controllers;

[Route("api/[controller]")]
public class WeatherForecastController : ControllerBase
{
    [HttpPost]
    public IActionResult Post([FromForm] Demo demo)
    {
        var zz = demo;
        return Ok("Temo");
    }
}

public record Demo
{

    public Question Question { get; set; }

    public Answer[] Answer { get; set; }

    public string Mindo { get; set; }

}

public record Question
{
    public IFormFile[] Files { get; set; }

    public string Text { get; set; }
}


public record Answer
{
    public IFormFile[] Files { get; set; }

    public string Text { get; set; }
}
