using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Application.Features.Assets.Commands.CreateAsset
{
    public class CreateAssetCommandValidator : AbstractValidator<CreateAssetCommand>
    {

        public CreateAssetCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("{PropertyName} field cant be empty")
                .MaximumLength(100).WithMessage("{PropertyName} cant be more than 100 chars");

            RuleFor(x => x.SerialNumber)
                .NotEmpty().WithMessage("{PropertyName} field cant be empty");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be more than 0");
                
        }
    }
}
