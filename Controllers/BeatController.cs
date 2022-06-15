using Microsoft.AspNetCore.Mvc;
using Model.Data;

namespace PairServer.Controllers;

[ApiController]
[Route("v1/heartbeat")]
public class BeatController : ControllerBase
{
    [HttpGet("update/{serverID}")]
    public async Task<IActionResult> Update(string serverID)
    {
        if (string.IsNullOrEmpty(serverID) || HeartbeatHandler.ServerList.All(s => s.ServerID != serverID))
            return Ok(false);

        await Task.Delay(20);

        Server serverObj = HeartbeatHandler.ServerList.Single(s => s.ServerID == serverID);
        var datetimeCopy = DateTime.Now;
        serverObj.LastHeartbeat = datetimeCopy;
        serverObj.NotifiedStatus = false;

        return Ok(true);
    }
}