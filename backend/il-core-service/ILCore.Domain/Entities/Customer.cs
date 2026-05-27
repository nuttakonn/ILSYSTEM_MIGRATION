namespace ILCore.Domain.Entities;

public class Customer
{
    public int Id { get; private set; }
    public string CitizenId { get; private set; } = string.Empty;
    public string FirstNameTh { get; private set; } = string.Empty;
    public string LastNameTh { get; private set; } = string.Empty;
    public string? FirstNameEn { get; private set; }
    public string? LastNameEn { get; private set; }
    public DateTime DateOfBirth { get; private set; }
    public string PrimaryPhone { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Private constructor for ORM/Dapper
    private Customer() { }

    public Customer(string citizenId, string firstNameTh, string lastNameTh, DateTime dateOfBirth, string primaryPhone)
    {
        CitizenId = citizenId;
        FirstNameTh = firstNameTh;
        LastNameTh = lastNameTh;
        DateOfBirth = dateOfBirth;
        PrimaryPhone = primaryPhone;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateProfile(string firstNameTh, string lastNameTh, string? firstNameEn, string? lastNameEn, string primaryPhone)
    {
        FirstNameTh = firstNameTh;
        LastNameTh = lastNameTh;
        FirstNameEn = firstNameEn;
        LastNameEn = lastNameEn;
        PrimaryPhone = primaryPhone;
    }
}
