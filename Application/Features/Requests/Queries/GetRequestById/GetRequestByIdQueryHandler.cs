using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Requests.Queries.GetRequestById
{
    public class GetRequestByIdQueryHandler : IQueryHandler<GetRequestByIdQuery, RequestDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetRequestByIdQueryHandler> _logger;

        public GetRequestByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetRequestByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<RequestDto> Handle(GetRequestByIdQuery request, CancellationToken cancellationToken)
        {
            var requestDto = await _unitOfWork.Repository<Request>()
                .Query(r => r.Id == request.Id)
                .Select(RequestDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (requestDto is null)
            {
                _logger.LogWarning("Request with ID {RequestId} not found.", request.Id);
                throw new KeyNotFoundException($"Request with ID {request.Id} not found.");
            }

            return requestDto;
        }
    }
}