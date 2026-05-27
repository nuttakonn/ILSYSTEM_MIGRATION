using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Data;
using MediatR;
using BuildingBlocks.Data;
using ILCore.Domain.Entities;

namespace ILCore.Application.Customers;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Customer?> GetByCitizenIdAsync(string citizenId, CancellationToken ct = default);
    Task<(IEnumerable<Customer> Items, int TotalCount)> SearchAsync(string? searchTerm, int page, int pageSize, CancellationToken ct = default);
    Task<int> CreateAsync(Customer customer, IDbTransaction? transaction = null, CancellationToken ct = default);
    Task UpdateAsync(Customer customer, IDbTransaction? transaction = null, CancellationToken ct = default);
}

public record GetCustomersQuery(string? SearchTerm, int Page, int PageSize) : IRequest<PaginatedList<CustomerDto>>;
public record GetCustomerByIdQuery(int Id) : IRequest<CustomerDto?>;

public class CustomerQueryHandlers : 
    IRequestHandler<GetCustomersQuery, PaginatedList<CustomerDto>>,
    IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    private readonly ICustomerRepository _repository;

    public CustomerQueryHandlers(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaginatedList<CustomerDto>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _repository.SearchAsync(request.SearchTerm, request.Page, request.PageSize, cancellationToken);
        
        var dtos = items.Select(c => new CustomerDto(
            c.Id, c.CitizenId, c.FirstNameTh, c.LastNameTh, c.FirstNameEn, c.LastNameEn, c.DateOfBirth, c.PrimaryPhone, c.IsActive
        ));

        return new PaginatedList<CustomerDto>(dtos, totalCount, request.Page, request.PageSize);
    }

    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var c = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (c == null) return null;

        return new CustomerDto(
            c.Id, c.CitizenId, c.FirstNameTh, c.LastNameTh, c.FirstNameEn, c.LastNameEn, c.DateOfBirth, c.PrimaryPhone, c.IsActive
        );
    }
}
