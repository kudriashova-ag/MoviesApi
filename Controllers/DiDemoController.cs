using Microsoft.AspNetCore.Mvc;
using MoviesApi.Infractructure.Demo;

namespace MoviesApi.WebApi.Controllers;

/// <summary>Демо: Transient, Scoped і Singleton на практиці.</summary>
[ApiController]
[Route("api/di-demo")]
public class DiDemoController : ControllerBase
{
    private readonly ITransientOperation _transient;
    private readonly IScopedOperation _scoped;
    private readonly ISingletonOperation _singleton;
    private readonly OperationReporter _reporter;

    // В ОДНОМУ запиті DI створює контролер і OperationReporter — обидва просять ті самі три інтерфейси.
    public DiDemoController(
        ITransientOperation transient,
        IScopedOperation scoped,
        ISingletonOperation singleton,
        OperationReporter reporter)
            {
                _transient = transient;
                _scoped = scoped;
                _singleton = singleton;
                _reporter = reporter;
            }

    /// <summary>Номери об'єктів Operation для трьох життєвих циклів.</summary>
    /// <remarks>
    /// Transient — різні навіть в одному запиті. Scoped — однакові в межах запиту, нові в наступному.
    /// Singleton — однакові завжди, доки працює застосунок.
    /// </remarks>
    [HttpGet("lifetimes")]
    [ProducesResponseType(typeof(LifetimesReport), StatusCodes.Status200OK)]
    public ActionResult<LifetimesReport> GetLifetimes()
    {
        var report = new LifetimesReport(
        Transient: Compare(_transient.OperationId, _reporter.Transient),
        Scoped: Compare(_scoped.OperationId, _reporter.Scoped),
        Singleton: Compare(_singleton.OperationId, _reporter.Singleton));

        return Ok(report);
    }

    private static LifetimeIds Compare(string inController, string inReporter) =>
    new(inController, inReporter, inController == inReporter);
}

