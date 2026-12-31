using StokvelVault.Application.DTOs;
using StokvelVault.Application.Interfaces;
using StokvelVault.Domain.Entities;
using StokvelVault.Domain.Enums;

namespace StokvelVault.Application.Services;

public class StokvelLedgerService
{
    private readonly IStokvelDbContext _db;

    public StokvelLedgerService(IStokvelDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<GroupDetailsDto> GetAllGroups()
    {
        return _db.Groups
            .ToList()
            .Select(MapGroupToDto)
            .ToList();
    }

    public GroupDetailsDto? GetGroupById(Guid groupId)
    {
        var group = _db.Groups.FirstOrDefault(g => g.Id == groupId);
        return group is null ? null : MapGroupToDto(group);
    }

    public IReadOnlyList<ContributionDto> GetGroupContributions(Guid groupId)
    {
        return _db.Contributions
            .Where(c => c.GroupId == groupId)
            .OrderByDescending(c => c.SubmittedAtUtc)
            .ToList()
            .Select(MapContributionToDto)
            .ToList();
    }

    public IReadOnlyList<LedgerEntry> GetGroupLedgerEntries(Guid groupId)
    {
        return _db.LedgerEntries
            .Where(l => l.GroupId == groupId)
            .OrderBy(l => l.RecordedAtUtc)
            .ToList();
    }


    public async Task<GroupDetailsDto> CreateGroupAsync(CreateGroupRequest request, CancellationToken ct = default)
    {
        var group = new StokvelGroup(request.Name, request.MonthlyTargetZar, request.PayoutDayOfMonth);
        _db.AddGroup(group);
        await _db.SaveChangesAsync(ct);

        return MapGroupToDto(group);
    }

    public async Task<MemberSummaryDto> AddMemberAsync(Guid groupId, AddMemberRequest request, CancellationToken ct = default)
    {
        var group = _db.Groups.FirstOrDefault(g => g.Id == groupId)
            ?? throw new KeyNotFoundException($"Stokvel group {groupId} was not found.");

        var member = group.AddMember(request.FullName, request.PhoneNumber);
        _db.AddMember(member);
        await _db.SaveChangesAsync(ct);

        return new MemberSummaryDto(
            member.Id,
            member.FullName,
            member.PhoneNumber,
            member.PayoutOrderIndex,
            member.CurrentBalanceZar);
    }

    public async Task<ContributionDto> LogContributionAsync(Guid groupId, LogContributionRequest request, CancellationToken ct = default)
    {
        var member = _db.Members.FirstOrDefault(m => m.Id == request.MemberId && m.GroupId == groupId)
            ?? throw new KeyNotFoundException($"Member {request.MemberId} does not belong to group {groupId}.");

        var contribution = new Contribution(
            groupId,
            member.Id,
            request.ClaimedAmountZar,
            request.PaymentReference,
            request.ProofBlobUrl);

        _db.AddContribution(contribution);
        await _db.SaveChangesAsync(ct);

        return MapContributionToDto(contribution);
    }

    public async Task<ContributionDto> ReconcileContributionAsync(Guid contributionId, decimal extractedAmountZar, CancellationToken ct = default)
    {
        var contribution = _db.Contributions.FirstOrDefault(c => c.Id == contributionId)
            ?? throw new KeyNotFoundException($"Contribution {contributionId} was not found.");

        var member = _db.Members.FirstOrDefault(m => m.Id == contribution.MemberId)
            ?? throw new KeyNotFoundException($"Member {contribution.MemberId} was not found.");

        contribution.ReconcileWithExtractedAmount(extractedAmountZar);

        if (contribution.Status == ContributionStatus.Verified)
        {
            member.Credit(contribution.VerifiedAmountZar!.Value);

            var ledgerEntry = new LedgerEntry(
                contribution.GroupId,
                member.Id,
                LedgerEntryType.Credit,
                contribution.VerifiedAmountZar.Value,
                member.CurrentBalanceZar,
                $"Verified contribution ({contribution.PaymentReference})",
                contribution.Id);

            _db.AddLedgerEntry(ledgerEntry);
        }

        await _db.SaveChangesAsync(ct);
        return MapContributionToDto(contribution);
    }

    private static GroupDetailsDto MapGroupToDto(StokvelGroup group)
    {
        var members = group.Members
            .OrderBy(m => m.PayoutOrderIndex)
            .Select(m => new MemberSummaryDto(
                m.Id,
                m.FullName,
                m.PhoneNumber,
                m.PayoutOrderIndex,
                m.CurrentBalanceZar))
            .ToList();

        return new GroupDetailsDto(
            group.Id,
            group.Name,
            group.MonthlyTargetZar,
            group.PayoutDayOfMonth,
            members.Sum(m => m.CurrentBalanceZar),
            members);
    }

    private static ContributionDto MapContributionToDto(Contribution c) =>
        new(
            c.Id,
            c.GroupId,
            c.MemberId,
            c.ClaimedAmountZar,
            c.VerifiedAmountZar,
            c.PaymentReference,
            c.Status.ToString(),
            c.DisputeReason,
            c.SubmittedAtUtc);
}
