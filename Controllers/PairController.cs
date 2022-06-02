using Microsoft.AspNetCore.Mvc;
using Model.Services;
using PairServer;
using Shared.ApiErrors;
using Shared.Dto;

namespace PairServer.Controllers;

[ApiController]
[Route("v1/explorer")]
public class PairController : ControllerBase
{
    private readonly IPairServices _pairServices;

    public PairController(IPairServices pairServices)
    {
        _pairServices = pairServices;
    }

    [HttpGet("status")]
    public IActionResult Status()
    {
        return Ok(Flow.ExplorerRunning);
    }

    [HttpGet("resume")]
    public IActionResult ResumeAll()
    {
        if (Flow.ExplorerRunning)
            return BadRequest(new InternalServerError("explorer_already_running"));

        Flow.ExplorerRunning = true;
        Task.Run(Flow.StartupStart);

        return Ok(true);
    }

    [HttpGet("stop")]
    public IActionResult StopAll()
    {
        if (!Flow.ExplorerRunning)
            return BadRequest(new InternalServerError("explorer_not_running"));

        Flow.ExplorerRunning = false;

        return Ok(true);
    }

    [HttpGet("get/{factoryAddr}/{positionFrom:int}/{ammounToTake:int}")]
    public async Task<IActionResult> GetPairs(string factoryAddr, int positionFrom, int ammounToTake)
    {
        IEnumerable<PairDto> ourPairs = await _pairServices.GetPairs(factoryAddr, positionFrom, ammounToTake);

        if (!ourPairs.Any())
            return BadRequest(new InternalServerError("ourPairs_is_empty"));

        return Ok(ourPairs);
    }

    [HttpGet("count/{factoryAddr}")]
    public async Task<IActionResult> CountPairs(string factoryAddr) =>
        Ok(await _pairServices.GetPairsCount(factoryAddr));

    [HttpGet("exists/{pairAddr}")]
    public async Task<IActionResult> PairExists(string pairAddr) =>
        Ok(await _pairServices.PairExists(pairAddr.ToLower()));

    [HttpGet("pair/{pairAddr}")]
    public async Task<IActionResult> GetPairDataByAddress(string pairAddr)
    {
        PairDto? possiblePairData = await _pairServices.GetPairDataFromAddr(pairAddr.ToLower());

        if (possiblePairData is null)
            return BadRequest(new InternalServerError("pair_not_found"));

        return Ok(possiblePairData);
    }

    [HttpGet("reserves/status")]
    public IActionResult ReservesStatus()
    {
        return Ok(Flow.UpdatingReserves);
    }


    [HttpGet("reserves/start")]
    public async Task<IActionResult> LaunchAllReservesTasks()
    {
        if (Flow.UpdatingReserves)
            return BadRequest(new InternalServerError("reserve_update_already_running"));

        Flow.UpdatingReserves = true;
        Task.Run(Flow.StartReservesTask);

        return Ok(true);
    }

    [HttpGet("reserves/stop")]
    public async Task<IActionResult> StopAllReservesTasks()
    {
        if (!Flow.UpdatingReserves)
            return BadRequest(new InternalServerError("reserve_update_not_running"));

        Flow.UpdatingReserves = false;

        // Reset websocket
        WebSocketHandler.InstanceRunning = false;
        WebSocketHandler.FirstMessage = false;

        // Reset these
        Flow.PairServicesForReservesTuple = new();
        Flow.FactoryReservesStatusMap = new();

        return Ok(true);
    }

    [HttpGet("decimals/start")]
    public async Task<IActionResult> StartGettingDecimals()
    {
        if (Flow.GettingDecimals)
            return BadRequest(new InternalServerError("get_decimals_already_running"));

        Flow.GettingDecimals = true;
        Task.Run(Flow.JustGetDecimals);

        return Ok(true);
    }

    [HttpGet("decimals/stop")]
    public async Task<IActionResult> StopGettingDecimals()
    {
        if (!Flow.GettingDecimals)
            return BadRequest(new InternalServerError("get_decimals_not_running"));

        Flow.GettingDecimals = false;

        return Ok(true);
    }
}