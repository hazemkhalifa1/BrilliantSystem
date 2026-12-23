using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Customers.Commands;

public sealed class CreateCustomerCommandHandler : ICommandHandler<CreateCustomerCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateCustomerCommandHandler> _logger;
    private readonly ICustomerService _customerService;
    public CreateCustomerCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateCustomerCommandHandler> logger, ICustomerService customerService)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _customerService = customerService;
    }

    public async Task<bool> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var requestEmails = request.ContactPeople.Select(r => r.Email).ToList();

        if (await _unitOfWork.Repository<Customer>().ExistsAsync(
                c => c.ContactPeople.Any(cp => requestEmails.Contains(cp.Email)), cancellationToken))
        {
            _logger.LogWarning("Attempted to create a customer with a duplicate email.");
            throw new ConflictException($"Attempted to create a customer with a duplicate email.");
        }

        await _customerService.CreateCustomerAsync(request.Name, request.Address, request.TaxCardDocument, request.CommercialRegisterDocument, request.VatCertificateDocument, request.ManufacturingCertificateDocument, request.ContactPeople, cancellationToken);
        return true;
    }
}
