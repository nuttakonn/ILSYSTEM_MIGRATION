using System;
using Shared.Contracts.Workflow;

namespace Workflow.API.Models;

public record ApprovalTaskDto(
    string TaskId,
    string ApplicationId,
    int Level,
    string AssignedTo,
    string AssignedBranch,
    DateTime CreatedAt,
    DateTime? SlaDeadline,
    string ConcurrencyToken
);

public record ProcessApprovalDto(
    string ApplicationId,
    string TaskId,
    bool IsApproved,
    bool IsRework,
    string Notes,
    string ConcurrencyToken
);

public record ApprovalDecision(
    string ApplicationId,
    string ApproverId,
    bool Approved,
    string? Notes
);
