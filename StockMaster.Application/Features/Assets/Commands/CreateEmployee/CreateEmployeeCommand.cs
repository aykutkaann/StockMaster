using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Application.Features.Assets.Commands.CreateEmployee
{
    public class CreateEmployeeCommand : IRequest<Guid>
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }

    }
}
