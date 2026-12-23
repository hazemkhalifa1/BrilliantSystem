using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.BOQRequests.Commands.AcceptBOQRequest
{
    public class AcceptBOQRequestCommandHandler : ICommandHandler<AcceptBOQRequestCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestService _requestService;
        private readonly ICustomerService _customerService;
        private readonly ISequenceService _sequenceService;
        private readonly ILogger<AcceptBOQRequestCommandHandler> _logger;

        public AcceptBOQRequestCommandHandler(IUnitOfWork unitOfWork, IRequestService requestService, ICustomerService customerService, ILogger<AcceptBOQRequestCommandHandler> logger, ISequenceService sequenceService)
        {
            _unitOfWork = unitOfWork;
            _requestService = requestService;
            _customerService = customerService;
            _logger = logger;
            _sequenceService = sequenceService;
        }

        public async Task<bool> Handle(AcceptBOQRequestCommand request, CancellationToken cancellationToken)
        {
            #region Create Customer
            //if (await _requestService.IsCurrentStepFinalAsync(request.RequestId, cancellationToken))
            //{
            //    var sales = await _unitOfWork.Repository<SalesData>().SingleOrDefaultAsync(s => s.RequestId == request.RequestId, cancellationToken);
            //    if (sales is null)
            //    {
            //        _logger.LogError("SalesData with RequestId {RequestId} not found.", request.RequestId);
            //        throw new KeyNotFoundException($"SalesData with RequestId {request.RequestId} not found.");
            //    }
            //    if (request.ProjectFiles is not null)
            //    {
            //        sales.ProjectFiles = request.ProjectFiles.Select(pf => new ProjectFile
            //        {
            //            FileName = pf.FileName,
            //            FilePath = pf.FilePath
            //        }).ToList();
            //    }
            //    _unitOfWork.Repository<SalesData>().Update(sales);
            //    var createCustomerResult = await _customerService.CreateCustomerAsync(request.CustomerName, sales.Location, null, null, null, null, sales.ContactPeople.Select(cp => new ContactPersonDto
            //    {
            //        Name = cp.Name,
            //        Email = cp.Email,
            //        PhoneNumber = cp.PhoneNumber
            //    }).ToList(), cancellationToken);

            //    var project = new Project
            //    {
            //        Name = sales.FactoryName,
            //        CustomerId = createCustomerResult,
            //        Description = sales.Question,
            //        ProjectNum = await _sequenceService.NextAsync(ISequenceService.Project),
            //        ProjectFiles = sales.ProjectFiles
            //    };
            //    await _unitOfWork.Repository<Project>().AddAsync(project, cancellationToken);
            //} 
            #endregion
            var acceptRequestResult = await _requestService.AcceptRequestAsync(request.RequestId, request.EmployeeId, request.RoleName, request.Comment, cancellationToken);

            return acceptRequestResult;
        }
    }
}