
using System.Data;
using FluentValidation;
using TimeSheet.Application.Client.Commands.UpdateClient;

namespace TimeSheet.Application.Validators.ClientValidators;

public class UpdateClientValidator : AbstractValidator<UpdateClientCommand>
{
    public UpdateClientValidator()
    {
        RuleFor(x=> x.id)
            .NotEmpty();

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

        RuleFor(x=> x.Request.country)
            .IsInEnum();

    }    


}