using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.LeaveRecordRequests.Commands.CreateLeaveRecordRequest
{
    public class CreateLeaveRecordRequestCommandHandler : ICommandHandler<CreateLeaveRecordRequestCommand, bool>
    {
        private static readonly Guid DefaultLeaveRequestWorkflowId = Guid.Parse("1127DC4D-EE0C-4778-A367-D46AE0EA004F");

        private readonly IRequestService _requestService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateLeaveRecordRequestCommandHandler> _logger;

        public CreateLeaveRecordRequestCommandHandler(IRequestService requestService, ILogger<CreateLeaveRecordRequestCommandHandler> logger, IUnitOfWork unitOfWork)
        {
            _requestService = requestService;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(CreateLeaveRecordRequestCommand request, CancellationToken cancellationToken)
        {
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var workflow = await _unitOfWork.Repository<Workflow>()
                    .Query(w => w.RequestType == RequestType.LeaveRequest)
                    .FirstOrDefaultAsync(cancellationToken);

                var workflowId = workflow?.Id ?? DefaultLeaveRequestWorkflowId;

                var employee = await _unitOfWork.Repository<Employee>()
                    .GetByIdAsync(request.EmployeeId, cancellationToken);

                if (employee == null)
                {
                    _logger.LogError("Employee with ID {EmployeeId} not found.", request.EmployeeId);
                    throw new ArgumentException($"Employee with ID {request.EmployeeId} not found.");
                }

                var requestId = await _requestService.AddRequestAsync(request.EmployeeId,
                                                                      workflowId,
                                                                      RequestType.LeaveRequest,
                                                                      $"Employee {employee.Name} Request to leave in {request.LeaveDate} for {request.Days} days becouse {request.Reason}",
                                                                      cancellationToken);

                var leaveRecord = new LeaveRecord
                {
                    Days = request.Days,
                    EmployeeId = employee.Id,
                    LeaveDate = request.LeaveDate,
                    ToDate = request.ToDate,
                    Notes = request.Notes,
                    Reason = request.Reason,
                    RequestId = requestId
                };

                await _unitOfWork.Repository<LeaveRecord>().AddAsync(leaveRecord, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await trans.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Error occurred while creating leave record request.");
                throw;
            }
        }
    }
}