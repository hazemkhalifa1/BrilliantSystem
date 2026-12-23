using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.SalesDatas.Commands.AddSalesDataFiles
{
    public sealed class AddSalesDataFilesCommandHandler : ICommandHandler<AddSalesDataFilesCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AddSalesDataFilesCommandHandler> _logger;

        public AddSalesDataFilesCommandHandler(IUnitOfWork unitOfWork, ILogger<AddSalesDataFilesCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(AddSalesDataFilesCommand request, CancellationToken cancellationToken)
        {
            var salesData = await _unitOfWork.Repository<SalesData>()
                .Query(s => s.Id == request.SalesDataId)
                .SingleOrDefaultAsync(cancellationToken);

            if (salesData is null)
            {
                _logger.LogWarning("Add files failed: sales data {SalesDataId} not found.", request.SalesDataId);
                throw new NotFoundException($"SalesData with id : {request.SalesDataId} is not found");
            }

            foreach (var file in request.Files)
            {
                salesData.ProjectFiles.Add(new ProjectFile
                {
                    FileName = file.FileName,
                    FilePath = file.FilePath,
                });
            }

            _unitOfWork.Repository<SalesData>().Update(salesData);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return true;
        }
    }
}
