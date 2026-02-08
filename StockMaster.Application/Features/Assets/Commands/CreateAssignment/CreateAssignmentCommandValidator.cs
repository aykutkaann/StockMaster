using FluentValidation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace StockMaster.Application.Features.Assets.Commands.CreateAssignment
{
    public class CreateAssignmentCommandValidator : AbstractValidator<CreateAssignmentCommand>
    {
        public CreateAssignmentCommandValidator()
        {
            RuleFor(x => x.AssetId).NotEmpty().WithMessage("You should select an asset");
            RuleFor(x => x.EmployeeId).NotEmpty().WithMessage("You should select an employee");
        }    
    }
}
