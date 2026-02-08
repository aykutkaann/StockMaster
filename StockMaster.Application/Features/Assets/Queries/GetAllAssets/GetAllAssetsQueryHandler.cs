using AutoMapper;
using MediatR;
using StockMaster.Application.DTOs;
using StockMaster.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Application.Features.Assets.Queries.GetAllAssets
{
    public class GetAllAssetsQueryHandler : IRequestHandler< GetAllAssetsQuery, List<AssetDto>>
    {

        private readonly IAssetRepository _assetRepository;
        private readonly IMapper _mapper;

        public GetAllAssetsQueryHandler(IAssetRepository assetRepository, IMapper mapper)
        {
            _assetRepository = assetRepository;
            _mapper = mapper;
        }

        public async Task<List<AssetDto>> Handle(GetAllAssetsQuery request, CancellationToken cancellation)
        {

            //1-pull the Data from database
            var assetList = await _assetRepository.GetAllAsync();

            //2- Entity --> Dto
            var assetDto =  _mapper.Map<List<AssetDto>>(assetList);

            //3- Return

            return assetDto;
        }
    }
}
