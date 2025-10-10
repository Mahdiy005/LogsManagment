using FluentValidation;
using LogsManagment.Core.Features.Logs.Commands.Models;

namespace LogsManagment.Core.Features.Logs.Commands.Validators
{
    public class AddLogValidator : AbstractValidator<AddLogCommandModel>
    {
        private readonly Data.AppContext appContext;

        public AddLogValidator(Data.AppContext _appContext)
        {
            appContext = _appContext;
        }
        public AddLogValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.");

        }
    }
}
