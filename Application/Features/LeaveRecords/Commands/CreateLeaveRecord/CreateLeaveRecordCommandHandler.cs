using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.LeaveRecords.Commands.CreateLeaveRecord
{
    public class CreateLeaveRecordCommandHandler : IQueryHandler<CreateLeaveRecordCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateLeaveRecordCommandHandler> _logger;

        public CreateLeaveRecordCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateLeaveRecordCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(CreateLeaveRecordCommand request, CancellationToken cancellationToken)
        {

            if (await _unitOfWork.Repository<LeaveRecord>().Query().AnyAsync(x => x.LeaveDate == request.LeaveDate && x.EmployeeId == request.EmployeeId && x.ToDate == request.ToDate && x.Days == request.Days, cancellationToken))
            {
                _logger.LogError("This leave record already exists");
                throw new ArgumentException("This leave record already exists");
            }

            var existingRecord = await _unitOfWork.Repository<LeaveRecord>().Query().Where(x => x.ToDate == request.LeaveDate.AddDays(-1) && x.EmployeeId == request.EmployeeId && x.Reason == request.Reason).FirstOrDefaultAsync(cancellationToken);
            if (existingRecord != null)
            {
                existingRecord.Days += request.Days;
                existingRecord.ToDate = request.ToDate;
                var result1 = await _unitOfWork.CompleteAsync(cancellationToken);

                if (result1 <= 0)
                {
                    _logger.LogError("Creating LeaveRecord Failed");
                    throw new Exception("Failed to create LeaveRecord");
                }

                return true;
            }

            var entity = CreateLeaveRecordCommand.ToEntity(request);
            await _unitOfWork.Repository<LeaveRecord>().AddAsync(entity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating LeaveRecord Failed");
                throw new Exception("Failed to create LeaveRecord");
            }

            return true;
        }
    }
}
