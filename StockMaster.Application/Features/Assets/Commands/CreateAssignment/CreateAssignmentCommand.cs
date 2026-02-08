using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Application.Features.Assets.Commands.CreateAssignment
{
    public class CreateAssignmentCommand : IRequest<Guid>
    {
        public Guid AssetId { get; set; }
        public Guid EmployeeId { get; set; }

    }
}
