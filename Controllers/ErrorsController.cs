using System.Net;
using Microsoft.AspNetCore.Mvc;
using Shared.ApiErrors;

namespace PairServer.Controllers;

[ApiController]
[Route("errors")]
public class ErrorsController : ControllerBase
{
    [HttpGet("{code:int}")]
    public Task<ObjectResult> Error(int code)
    {
        HttpStatusCode parsedCode = (HttpStatusCode)code;
        ApiError error = new ApiError(code, parsedCode.ToString());

        return Task.FromResult(new ObjectResult(error));
    }
}