
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/diagnostics")]
public class DiagnosticsController : ControllerBase
{
    public DiagnosticsController(
        TransientService t1,
        TransientService t2,
        ScopedService s1,
        ScopedService s2,
        SingletonService g1,
        SingletonService g2)
    {
        T1 = t1; T2 = t2;
        S1 = s1; S2 = s2;
        G1 = g1; G2 = g2;
    }

    public TransientService T1 { get; }
    public TransientService T2 { get; }
    public ScopedService S1 { get; }
    public ScopedService S2 { get; }
    public SingletonService G1 { get; }
    public SingletonService G2 { get; }

    [HttpGet("lifetimes")]
    public IActionResult Get() => Ok(new {
        TransientA = T1.GetId(),
        TransientB = T2.GetId(),
        ScopedA = S1.GetId(),
        ScopedB = S2.GetId(),
        SingletonA = G1.GetId(),
        SingletonB = G2.GetId()
    });
}
