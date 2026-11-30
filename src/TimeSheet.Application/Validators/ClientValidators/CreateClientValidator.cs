
using System.Data;
using FluentValidation;
using TimeSheet.Application.Client.Commands.CreateClient;

namespace TimeSheet.Application.Validators.ClientValidators;

public class CreateClientValidator : AbstractValidator<CreateClientCommand>
{
    public CreateClientValidator()
    {
        RuleFor(x=> x.Request.Name)
            .NotEmpty()
            .MaximumLength(100);
        
        RuleFor(x=> x.Request.Address)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x=> x.Request.City)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x=> x.Request.Zip)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x=> x.Request.Country)
            .IsInEnum();

    }    


}