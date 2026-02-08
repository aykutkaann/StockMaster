using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;


namespace StockMaster.Application.Features.Assets.Commands.CreateEmployee
{
    public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
    {

        public CreateEmployeeCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.FullName)
                .NotEmpty()
                .MaximumLength(30);
            
        }
    }
}
