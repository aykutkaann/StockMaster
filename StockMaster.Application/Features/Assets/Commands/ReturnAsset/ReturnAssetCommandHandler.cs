using MediatR;
using StockMaster.Application.Exceptions;
using StockMaster.Application.Interfaces;
using StockMaster.Domain.Entities;
using StockMaster.Domain.Enums;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StockMaster.Application.Features.Assets.Commands.ReturnAsset
{
    public class ReturnAssetCommandHandler : IRequestHandler<ReturnAssetCommand>
    {
        private readonly IAssetRepository _assetRepository;
        private readonly IGenericRepository<AssetAssignment> _assignmentRepository;


        public ReturnAssetCommandHandler(
            IAssetRepository assetRepository,
            IGenericRepository<AssetAssignment> assignmentRepository)
        {
            _assetRepository = assetRepository;
            _assignmentRepository = assignmentRepository;
        }

        public async Task Handle(ReturnAssetCommand request, CancellationToken cancellation)
        {
            Asset asset = await _assetRepository.GetByIdAsync(request.AssetId);
            if(asset == null)
                throw new NotFoundException(nameof(Asset), request.AssetId);

            if (asset.Status != AssetStatus.Assigned)
                throw new Exception("This asset is not assigned");

            var activeAssignments = await _assignmentRepository.GetAsync(x => x.AssetId == asset.Id && x.ReturnDate == null);
            var currentAssignment = activeAssignments.FirstOrDefault();

            if (currentAssignment == null)
            {
            
                asset.Status = AssetStatus.Available;
                await _assetRepository.UpdateAsync(asset);
                return;


            }

            currentAssignment.ReturnDate = DateTime.UtcNow;
            asset.Status = AssetStatus.Available;

            await _assignmentRepository.UpdateAsync(currentAssignment);
            await _assetRepository.UpdateAsync(asset);

            return;
        }
    }
}
