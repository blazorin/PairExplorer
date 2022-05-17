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

    public IActionResult Resume()
    {
        if (Flow.ExplorerRunning)
            return BadRequest(new InternalServerError("flow_already_running"));

        Flow.ExplorerRunning = true;
        Task.Run(Flow.Start);

        return Ok(true);
    }

    public IActionResult Stop()
    {
        if (!Flow.ExplorerRunning)
            return BadRequest(new InternalServerError("flow_not_running"));

        Flow.ExplorerRunning = false;

        return Ok(true);
    }
}