namespace ILCore.Application.Customers;

public record CustomerDto(
    int Id,
    string CitizenId,
    string FirstNameTh,
    string LastNameTh,
    string? FirstNameEn,
    string? LastNameEn,
    DateTime DateOfBirth,
    string PrimaryPhone,
    bool IsActive
);

public record CreateCustomerDto(
    string CitizenId,
    string FirstNameTh,
    string LastNameTh,
    string? FirstNameEn,
    string? LastNameEn,
    DateTime DateOfBirth,
    string PrimaryPhone
);

public record UpdateCustomerDto(
    string FirstNameTh,
    string LastNameTh,
    string? FirstNameEn,
    string? LastNameEn,
    string PrimaryPhone
);

public record PaginatedList<T>(
    IEnumerable<T> Items,
    int TotalCount,
    int Page,
    int PageSize
);
