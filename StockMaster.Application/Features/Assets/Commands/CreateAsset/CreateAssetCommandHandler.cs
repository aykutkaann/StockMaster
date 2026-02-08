using AutoMapper;
using MediatR;
using StockMaster.Application.Interfaces;
using StockMaster.Domain.Entities;
using StockMaster.Domain.Enums;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace StockMaster.Application.Features.Assets.Commands.CreateAsset
{
    public class CreateAssetCommandHandler : IRequestHandler<CreateAssetCommand, Guid>
    {
        private readonly IAssetRepository _assetRepository;
        private readonly IMapper _mapper;

        public CreateAssetCommandHandler(IAssetRepository assetRepository, IMapper mapper)
        {
            _assetRepository = assetRepository;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(CreateAssetCommand request, CancellationToken cancellation)
        {
            Asset asset = new Asset
            {
                Name = request.Name,
                SerialNumber = request.SerialNumber,
                Price = request.Price,
                Status = AssetStatus.Available
            };
            await _assetRepository.AddAsync(asset);

            return asset.Id;
        }
    }
}
