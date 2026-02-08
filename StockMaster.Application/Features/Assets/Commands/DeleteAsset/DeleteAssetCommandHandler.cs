using MediatR;
using StockMaster.Application.Exceptions;
using StockMaster.Application.Interfaces;
using System.Threading;
using System.Threading.Tasks;
using StockMaster.Domain.Entities;

namespace StockMaster.Application.Features.Assets.Commands.DeleteAsset
{
    public class DeleteAssetCommandHandler : IRequestHandler<DeleteAssetCommand>
    {
        private readonly IAssetRepository _assetRepository;

        public DeleteAssetCommandHandler(IAssetRepository assetRepository)
        {
            _assetRepository = assetRepository;
        }

        public async Task Handle(DeleteAssetCommand request, CancellationToken cancellation)
        {
            var asset = await _assetRepository.GetByIdAsync(request.Id);

            if (asset == null)
                throw new NotFoundException(nameof(Asset), request.Id);

            await _assetRepository.RemoveAsync(asset);

            return;
        }
    }
}
