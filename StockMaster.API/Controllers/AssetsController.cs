using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockMaster.Application.Features.Assets.Commands.CreateAsset;
using StockMaster.Application.Features.Assets.Commands.DeleteAsset;
using StockMaster.Application.Features.Assets.Commands.ReturnAsset;
using StockMaster.Application.Features.Assets.Queries.GetAllAssets;

namespace StockMaster.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetsController : ControllerBase
    {


        private readonly IMediator _mediator;

        public AssetsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediator.Send(new GetAllAssetsQuery());
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsset(CreateAssetCommand command)
        {
            return Ok(await _mediator.Send(command));
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteAssetCommand { Id = id });

            return NoContent();
        }

        [HttpPut("return")]
        public async Task<IActionResult> ReturnAsset(ReturnAssetCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
