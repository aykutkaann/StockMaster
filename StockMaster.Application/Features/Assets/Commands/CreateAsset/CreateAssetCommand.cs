using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Application.Features.Assets.Commands.CreateAsset
{
    public class CreateAssetCommand : IRequest<Guid>
    {
        public string Name   { get; set; }
        public string SerialNumber { get; set; }
        public decimal Price { get; set; }
    }
}
