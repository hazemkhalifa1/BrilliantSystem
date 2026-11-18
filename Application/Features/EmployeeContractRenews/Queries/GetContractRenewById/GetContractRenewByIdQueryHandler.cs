using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.EmployeeContractRenews.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Queries.GetContractRenewById
{
    public class GetContractRenewByIdQueryHandler : IQueryHandler<GetContractRenewByIdQuery, ContractRenewDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetContractRenewByIdQueryHandler> _logger;

        public GetContractRenewByIdQueryHandler(
            IUnitOfWork unitOfWork,
            ILogger<GetContractRenewByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ContractRenewDto> Handle(GetContractRenewByIdQuery request, CancellationToken cancellationToken)
        {
            var contractRenew = await _unitOfWork.Repository<ContractRenew>()
                .Query(cr => cr.Id == request.Id)
                .AsNoTracking()
                .Select(ContractRenewDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (contractRenew is null)
            {
                _logger.LogWarning("ContractRenew with Id : {Id} NotFound", request.Id);
                throw new NotFoundException(nameof(ContractRenew), request.Id);
            }

            return contractRenew;
        }
    }
}
