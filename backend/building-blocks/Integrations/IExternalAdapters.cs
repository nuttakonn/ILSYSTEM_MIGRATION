namespace BuildingBlocks.Integrations;

public interface IAmloService
{
    Task<AmloResult> CheckPersonAsync(string citizenId, CancellationToken ct = default);
}

public interface INcbService
{
    Task<NcbResult> GetReportAsync(string citizenId, CancellationToken ct = default);
}

public interface IHisunService
{
    Task<HisunAccountInfo> GetAccountDetailsAsync(string accountNumber, CancellationToken ct = default);
    Task<HisunDisbursementResponse> DisburseFundsAsync(HisunDisbursementRequest request, CancellationToken ct = default);
    Task<HisunTransactionStatus> VerifyTransactionStatusAsync(string transactionId, CancellationToken ct = default);
}

public interface ISmsService
{
    Task<bool> SendSmsAsync(string phoneNumber, string message, CancellationToken ct = default);
}

public interface INotesService
{
    Task<bool> AddNoteAsync(string entityType, string entityId, string note, CancellationToken ct = default);
}

public record AmloResult(bool IsBlacklisted, string? Remarks);
public record NcbResult(string Status, decimal Score, string RawData);
public record HisunAccountInfo(string AccountNumber, decimal Balance, string Status);
public record HisunDisbursementRequest(string TransactionId, string AccountNumber, decimal Amount);
public record HisunDisbursementResponse(bool Success, string TransactionId, string? ErrorCode);
public record HisunTransactionStatus(string TransactionId, string Status);
