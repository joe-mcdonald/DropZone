using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private static readonly Random _random = new();

    [HttpPost]
    public IActionResult CreateRoom()
    {
        var roomId = _random.Next(10000, 99999).ToString();

        return Ok(new
        {
            roomId,
            expiresAt = DateTime.UtcNow.AddMinutes(15)
        });
    }
}
