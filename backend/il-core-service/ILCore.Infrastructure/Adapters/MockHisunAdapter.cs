using System;
using System.Threading;
using System.Threading.Tasks;
using BuildingBlocks.Integrations;
using BuildingBlocks.Middleware;
using Microsoft.Extensions.Logging;

namespace ILCore.Infrastructure.Adapters;

public class MockHisunAdapter : IHisunService
{
    private readonly ILogger<MockHisunAdapter> _logger;
    private readonly ICorrelationIdProvider _correlationIdProvider;

    public MockHisunAdapter(ILogger<MockHisunAdapter> logger, ICorrelationIdProvider correlationIdProvider)
    {
        _logger = logger;
        _correlationIdProvider = correlationIdProvider;
    }

    public Task<HisunAccountInfo> GetAccountDetailsAsync(string accountNumber, CancellationToken ct = default)
    {
        _logger.LogInformation("[Hisun] Fetching account details for {AccountNumber}. CorrelationId: {CorrelationId}", 
            accountNumber, _correlationIdProvider.GetCorrelationId());
        return Task.FromResult(new HisunAccountInfo(accountNumber, 100000m, "Active"));
    }

    public async Task<HisunDisbursementResponse> DisburseFundsAsync(HisunDisbursementRequest request, CancellationToken ct = default)
    {
        var correlationId = _correlationIdProvider.GetCorrelationId();
        _logger.LogInformation("[Hisun] Processing disbursement request {TransactionId} for account {AccountNumber} with amount {Amount}. CorrelationId: {CorrelationId}", 
            request.TransactionId, request.AccountNumber, request.Amount, correlationId);

        // Mock network delay
        await Task.Delay(100, ct);

        // Mock failure logic based on amount
        if (request.Amount == 9999) 
        {
            _logger.LogError("[Hisun] Simulating timeout for {TransactionId}. CorrelationId: {CorrelationId}", 
                request.TransactionId, correlationId);
            throw new TimeoutException("Hisun Gateway Timeout");
        }
        
        if (request.Amount == 8888)
        {
            _logger.LogWarning("[Hisun] Simulating rejected transaction for {TransactionId}. CorrelationId: {CorrelationId}", 
                request.TransactionId, correlationId);
            return new HisunDisbursementResponse(false, request.TransactionId, "ERR_INVALID_ACCOUNT");
        }

        _logger.LogInformation("[Hisun] Disbursement successful for {TransactionId}. CorrelationId: {CorrelationId}", 
            request.TransactionId, correlationId);
        return new HisunDisbursementResponse(true, request.TransactionId, null);
    }

    public Task<HisunTransactionStatus> VerifyTransactionStatusAsync(string transactionId, CancellationToken ct = default)
    {
        _logger.LogInformation("[Hisun] Verifying transaction status for {TransactionId}. CorrelationId: {CorrelationId}", 
            transactionId, _correlationIdProvider.GetCorrelationId());
        // In a real scenario, this queries the core banking system to check if a specific TransactionId exists and was successful.
        return Task.FromResult(new HisunTransactionStatus(transactionId, "Success"));
    }
}
