using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockMaster.Application.Features.Assets.Commands.CreateAsset;
using StockMaster.Application.Features.Assets.Commands.CreateAssignment;
using StockMaster.Application.Features.Assets.Queries.GetAssignmentList;
using System.Threading.Tasks;

namespace StockMaster.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssignmentsController : ControllerBase
    {

        private readonly IMediator _mediator;

        public AssignmentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAssignment(CreateAssignmentCommand command)
        {
            var result = await _mediator.Send(command);

            return Ok(result);
        }
        [HttpGet]
      public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAssignmentListQuery());
            return Ok(result);
        }

    }
}
