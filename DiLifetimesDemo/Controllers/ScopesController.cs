
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/scopes")]
public class ScopesController : ControllerBase
{
    private readonly ScopedService _scoped;
    private readonly IServiceProvider _provider;

    public ScopesController(ScopedService scoped, IServiceProvider provider)
    {
        _scoped = scoped;
        _provider = provider;
    }

    [HttpGet("compare")]
    public IActionResult Compare()
    {
        using var scope = _provider.CreateScope();
        var newScoped = scope.ServiceProvider.GetRequiredService<ScopedService>();
        return Ok(new {
            RequestScoped = _scoped.GetId(),
            ManualScopeScoped = newScoped.GetId()
        });
    }
}
