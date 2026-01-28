using Catalogue.API.DTOs.Responses.Common;
using Catalogue.Application.Cqrs.Commands.Common;
using Catalogue.Application.Cqrs.Interfaces;
using Catalogue.Application.Cqrs.Queries.Common;
using Catalogue.Application.Cqrs.Views.Common;
using Microsoft.AspNetCore.Mvc;

namespace Catalogue.API.Controllers.Common;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class CommonController : ControllerBase
{
    private IMediatorHandler MediatorHandler => HttpContext.RequestServices.GetRequiredService<IMediatorHandler>();

    #region Sucess responses

    protected IActionResult Ok<T>(T data, string? message = null)
    {
        var response = ApiResponse<T>.Ok(data, message);
        return base.Ok(response);
    }

    protected IActionResult Ok(string? message = null)
    {
        var response = ApiResponse.Ok(message);
        return base.Ok(response);
    }

    protected IActionResult Created<T>(string uri, T data, string? message = null)
    {
        var response = ApiResponse<T>.Ok(data, message);
        return base.Created(uri, response);
    }

    #endregion

    #region Error responses
    protected IActionResult BadRequest(string message)
    {
        var response = ApiResponse.Fail(message);
        return base.BadRequest(response);
    }

    protected IActionResult NotFound(string message)
    {
        var response = ApiResponse.Fail(message);
        return base.NotFound(response);
    }

    #endregion

    #region Command/Query Helpers
    // Command/Query Helpers
    protected async Task<IActionResult> SendCommand<TResponse, TData>(Command<TResponse, TData> command) 
        where TResponse : CommandResult<TData>
    {
        var result = await MediatorHandler.SendCommand(command);
        
        if (result.Success)
            return Ok(result.Data, result.Message);
        else
            return BadRequest(result.Message!);
    }

    protected async Task<IActionResult> SendQuery<TView>(Query<TView> query) 
        where TView : View
    {
        var result = await MediatorHandler.SendQuery(query);
        return Ok(result);
    }
    
    #endregion

    protected IActionResult PagedOk<T>(List<T> items, int totalCount, int page, int pageSize)
    {
        var pagedResponse = new PagedApiResponse<T>(items, totalCount, page, pageSize);
        return Ok(pagedResponse);
    }
}