using AdessoWorldLeague.Application.Operations.Draw.Commands.CreateDraw;
using AdessoWorldLeague.Application.Operations.Draw.Queries.GetById;
using AdessoWorldLeague.Application.Operations.Draw.Queries.GetHistory;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AdessoWorldLeague.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DrawController : ControllerBase
{
    private readonly IMediator _mediator;

    public DrawController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Yeni bir kura çeker
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CreateDrawResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreateDrawResponse>> CreateDraw([FromBody] CreateDrawRequest request)
    {
        var result = await _mediator.Send(request);
        return Ok(result);
    }

    /// <summary>
    /// Belirli bir kurayı getirir
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetDrawByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetDrawByIdResponse>> GetDrawById(int id)
    {
        var request = new GetDrawByIdRequest { DrawId = id };
        var result = await _mediator.Send(request);
        return Ok(result);
    }

    /// <summary>
    /// Tüm kura geçmişini getirir
    /// </summary>
    /// <returns>Kura listesi</returns>
    [HttpGet("history")]
    [ProducesResponseType(typeof(GetDrawHistoryResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetDrawHistoryResponse>> GetDrawHistory()
    {
        var request = new GetDrawHistoryRequest();
        var result = await _mediator.Send(request);
        return Ok(result);
    }
}

