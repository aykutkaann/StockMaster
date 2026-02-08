using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Application.Features.Assets.Commands.ReturnAsset
{
    public class ReturnAssetCommand : IRequest
    {

        public Guid AssetId { get; set; }
    }

}
