using System.Threading;
using System.Threading.Tasks;
using MediatR;
using BuildingBlocks.Data;
using BuildingBlocks.Integrations;
using ILCore.Domain.Entities;
using System;

namespace ILCore.Application.Customers;

public record CreateCustomerCommand(CreateCustomerDto Data) : IRequest<int>;
public record UpdateCustomerCommand(int Id, UpdateCustomerDto Data) : IRequest;

public class CustomerCommandHandlers : 
    IRequestHandler<CreateCustomerCommand, int>,
    IRequestHandler<UpdateCustomerCommand>
{
    private readonly ICustomerRepository _repository;
    private readonly IDb2TransactionScope _transactionScope;
    private readonly IAmloService _amloService;

    public CustomerCommandHandlers(
        ICustomerRepository repository, 
        IDb2TransactionScope transactionScope,
        IAmloService amloService)
    {
        _repository = repository;
        _transactionScope = transactionScope;
        _amloService = amloService;
    }

    public async Task<int> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        // 1. Integration Validation: AMLO Check
        var amloResult = await _amloService.CheckPersonAsync(request.Data.CitizenId, cancellationToken);
        if (amloResult.IsBlacklisted)
        {
            throw new InvalidOperationException($"Customer is blacklisted by AMLO: {amloResult.Remarks}");
        }

        // 2. Domain Validation: Unique Citizen ID
        var existing = await _repository.GetByCitizenIdAsync(request.Data.CitizenId, cancellationToken);
        if (existing != null)
        {
            throw new ArgumentException("Citizen ID already exists in the system.");
        }

        var customer = new Customer(
            request.Data.CitizenId,
            request.Data.FirstNameTh,
            request.Data.LastNameTh,
            request.Data.DateOfBirth,
            request.Data.PrimaryPhone
        );

        customer.UpdateProfile(request.Data.FirstNameTh, request.Data.LastNameTh, request.Data.FirstNameEn, request.Data.LastNameEn, request.Data.PrimaryPhone);

        // 3. Transaction Boundary
        int newId;
        try
        {
            newId = await _repository.CreateAsync(customer, _transactionScope.Transaction, cancellationToken);
            
            // Mocking an audit log insert here inside the same transaction
            // await _auditRepository.LogAsync("CustomerCreated", newId, _transactionScope.Transaction);
            
            _transactionScope.Commit();
        }
        catch
        {
            _transactionScope.Rollback();
            throw;
        }

        return newId;
    }

    public async Task Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (customer == null) throw new KeyNotFoundException("Customer not found.");

        customer.UpdateProfile(
            request.Data.FirstNameTh,
            request.Data.LastNameTh,
            request.Data.FirstNameEn,
            request.Data.LastNameEn,
            request.Data.PrimaryPhone
        );

        try
        {
            await _repository.UpdateAsync(customer, _transactionScope.Transaction, cancellationToken);
            _transactionScope.Commit();
        }
        catch
        {
            _transactionScope.Rollback();
            throw;
        }
    }
}
