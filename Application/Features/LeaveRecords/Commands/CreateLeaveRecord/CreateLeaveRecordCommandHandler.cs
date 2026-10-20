using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.LeaveRecords.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.LeaveRecords.Commands.CreateLeaveRecord
{
    public class CreateLeaveRecordCommandHandler : IQueryHandler<CreateLeaveRecordCommand, LeaveRecordDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateLeaveRecordCommandHandler> _logger;

        public CreateLeaveRecordCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateLeaveRecordCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<LeaveRecordDto> Handle(CreateLeaveRecordCommand request, CancellationToken cancellationToken)
        {
            var entity = CreateLeaveRecordCommand.ToEntity(request);

            if (_unitOfWork.Repository<LeaveRecord>().Query().Any(x => x.LeaveDate == entity.LeaveDate && x.EmployeeId == entity.EmployeeId && x.ToDate == entity.ToDate && x.Days == entity.Days))
            {
                _logger.LogError("This leave record already exists");
                throw new ArgumentException("This leave record already exists");
            }

            await _unitOfWork.Repository<LeaveRecord>().AddAsync(entity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating LeaveRecord Failed");
                throw new Exception("Failed to create LeaveRecord");
            }

            return LeaveRecordDto.FromEntity(entity);
        }
    }
}
