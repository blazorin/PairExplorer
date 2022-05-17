using Microsoft.AspNetCore.Mvc;
using Model.Services;
using PairServer;
using Shared.ApiErrors;

namespace PairServer.Controllers;

[ApiController]
[Route("[controller]")]
public class PairController : ControllerBase
{

    private readonly IPairServices _pairServices;
    public PairController(IPairServices pairServices)
    {
        _pairServices = pairServices;
    }

    [HttpGet]
    public IActionResult Status()
    {
        return Ok(Flow.ExplorerRunning);
    }

    public IActionResult ResumeAll()
    {
        if (Flow.ExplorerRunning)
            return BadRequest(new InternalServerError("explorer_already_running"));

        Flow.ExplorerRunning = true;
        Task.Run(Flow.StartupStart);

        return Ok(true);
    }

    public IActionResult StopAll()
    {
        if (!Flow.ExplorerRunning)
            return BadRequest(new InternalServerError("explorer_not_running"));

        Flow.ExplorerRunning = false;

        return Ok(true);
    }
}