using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockMaster.Application.Features.Assets.Commands.CreateAsset;
using StockMaster.Application.Features.Assets.Commands.CreateEmployee;

namespace StockMaster.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EmployeeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeCommand command)
        {
            return Ok(await _mediator.Send(command));
        }

    }
}
