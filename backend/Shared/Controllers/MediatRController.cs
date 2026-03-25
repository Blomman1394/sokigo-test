using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Sokigo.Notes.WebApi.Controllers;

[ApiController]
public abstract class MediatRController : ControllerBase
{
    IMediator? m_Mediator;

    protected IMediator Mediator =>
        m_Mediator ??= HttpContext.RequestServices.GetRequiredService<IMediator>();
}
