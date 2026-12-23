using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.SalesDatas.Commands.DeleteSalesDataFile
{
    public sealed class DeleteSalesDataFileCommandHandler : ICommandHandler<DeleteSalesDataFileCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteSalesDataFileCommandHandler> _logger;

        public DeleteSalesDataFileCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteSalesDataFileCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<string> Handle(DeleteSalesDataFileCommand request, CancellationToken cancellationToken)
        {
            var salesData = await _unitOfWork.Repository<SalesData>()
                .Query(s => s.Id == request.SalesDataId)
                .SingleOrDefaultAsync(cancellationToken);

            if (salesData is null)
            {
                _logger.LogWarning("Delete file failed: sales data {SalesDataId} not found.", request.SalesDataId);
                throw new NotFoundException($"SalesData with id : {request.SalesDataId} is not found");
            }

            var file = salesData.ProjectFiles.FirstOrDefault(f => f.Id == request.FileId);
            if (file is null)
            {
                _logger.LogWarning("Delete file failed: file {FileId} not found on sales data {SalesDataId}.", request.FileId, request.SalesDataId);
                throw new NotFoundException($"SalesData file with id : {request.FileId} is not found");
            }

            var path = file.FilePath;
            salesData.ProjectFiles.Remove(file);

            _unitOfWork.Repository<SalesData>().Update(salesData);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return path;
        }
    }
}
