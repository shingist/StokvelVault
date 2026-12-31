namespace StokvelVault.Application.DTOs;

public record CreateGroupRequest(string Name, decimal MonthlyTargetZar, int PayoutDayOfMonth);

public record AddMemberRequest(string FullName, string PhoneNumber);

public record LogContributionRequest(
    Guid MemberId,
    decimal ClaimedAmountZar,
    string PaymentReference,
    string ProofBlobUrl);

public record ReconcileReceiptRequest(decimal ExtractedAmountZar);

public record MemberSummaryDto(
    Guid Id,
    string FullName,
    string PhoneNumber,
    int PayoutOrderIndex,
    decimal CurrentBalanceZar);

public record GroupDetailsDto(
    Guid Id,
    string Name,
    decimal MonthlyTargetZar,
    int PayoutDayOfMonth,
    decimal TotalPoolBalanceZar,
    IReadOnlyList<MemberSummaryDto> Members);

public record ContributionDto(
    Guid Id,
    Guid GroupId,
    Guid MemberId,
    decimal ClaimedAmountZar,
    decimal? VerifiedAmountZar,
    string PaymentReference,
    string Status,
    string? DisputeReason,
    DateTime SubmittedAtUtc);
