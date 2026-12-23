using EmployeeApi.Application.Absents.Commands.DeleteAbsent;
using FluentValidation;

namespace EmployeeApi.Application.Absents.Commands.DeleteAbsent
{
    public class DeleteAbsentCommandValidator : AbstractValidator<DeleteAbsentCommand>
    {
        public DeleteAbsentCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
