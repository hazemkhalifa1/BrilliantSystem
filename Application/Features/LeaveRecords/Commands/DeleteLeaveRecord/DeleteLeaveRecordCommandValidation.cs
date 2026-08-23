using FluentValidation;

namespace BrilliantSystem.Application.Features.LeaveRecords.Commands.DeleteLeaveRecord
{
    public class DeleteLeaveRecordCommandValidation : AbstractValidator<DeleteLeaveRecordCommand>
    {
        public DeleteLeaveRecordCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
