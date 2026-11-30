
using FluentValidation;
using TimeSheet.Application.Project.Commands.UpdateProject;

namespace TimeSheet.Application.Validators.ProjectValidators;


public class UpdateProjectValidator: AbstractValidator<UpdateProjectCommand>
{
    public UpdateProjectValidator()
    {
        RuleFor(x=> x.id)
            .NotEmpty().WithMessage("Project id is required");

        RuleFor(x=> x.Request.Name)
            .NotEmpty().WithMessage("Project name is required")
            .MaximumLength(100).WithMessage("Project name cannot be longer then 100 characters")
            .Must(name=> name==name.Trim()).WithMessage("Project name must not start or end with spaces");

        RuleFor(x=>x.Request.Description)
            .MaximumLength(500).WithMessage("Description cannot be longer then 500 characters");
        
        RuleFor(x=>x.Request.Status)
            .IsInEnum().WithMessage("Project status is not valid");
            
        RuleFor(x=> x.Request.ClientId)
            .NotEmpty().WithMessage("Client is required");

        RuleFor(x=> x.Request.LeadID)
            .NotEmpty().WithMessage("Lead is required");

    }

}