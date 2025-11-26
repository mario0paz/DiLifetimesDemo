
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/singletons")]
public class SingletonsController : ControllerBase
{
    private readonly SingletonService _singleton;

    public SingletonsController(SingletonService singleton)
    {
        _singleton = singleton;
    }

    [HttpGet("safe-scoped")]
    public IActionResult GetSafeScoped()
    {
        return Ok(new {
            SingletonId = _singleton.GetId(),
            ScopedInside = _singleton.GetScopedFromTemporaryScope()
        });
    }
}
