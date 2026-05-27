using System;
using System.Threading.Tasks;
using Workflow.API.Interfaces;
using Workflow.API.Models;
using Shared.Contracts.Workflow;
using BuildingBlocks.Middleware;
using Microsoft.Extensions.Logging;

namespace Workflow.API.Services;

public class MockApprovalEngine : IApprovalEngine
{
    private readonly ILogger<MockApprovalEngine> _logger;
    private readonly ICorrelationIdProvider _correlationIdProvider;

    public MockApprovalEngine(ILogger<MockApprovalEngine> logger, ICorrelationIdProvider correlationIdProvider)
    {
        _logger = logger;
        _correlationIdProvider = correlationIdProvider;
    }

    public Task<WorkflowState> ProcessDecisionAsync(ApprovalDecision decision)
    {
        var correlationId = _correlationIdProvider.GetCorrelationId();
        _logger.LogInformation("[ApprovalEngine] Processing decision for Application {ApplicationId} by User {ApproverId}. Decision: {Decision}. CorrelationId: {CorrelationId}", 
            decision.ApplicationId, decision.ApproverId, decision.Approved ? "Approved" : "Rejected", correlationId);

        // Mock State Machine Execution
        // In a real scenario, this coordinates with IWorkflowStateResolver, ITransitionValidator, 
        // writes an audit log, and manages the IDb2TransactionScope.
        
        var newState = decision.Approved ? WorkflowState.Approved : WorkflowState.Rejected;
        
        _logger.LogInformation("[ApprovalEngine] Application {ApplicationId} transitioned to {NewState}. CorrelationId: {CorrelationId}", 
            decision.ApplicationId, newState, correlationId);
            
        return Task.FromResult(newState);
    }
}
