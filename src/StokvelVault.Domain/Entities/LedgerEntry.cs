using StokvelVault.Domain.Enums;

namespace StokvelVault.Domain.Entities;

public class LedgerEntry
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid GroupId { get; private set; }
    public Guid MemberId { get; private set; }
    public Guid? ContributionId { get; private set; }
    public LedgerEntryType EntryType { get; private set; }
    public decimal AmountZar { get; private set; }
    public decimal RunningBalanceZar { get; private set; }
    public string Description { get; private set; }
    public DateTime RecordedAtUtc { get; private set; } = DateTime.UtcNow;

    private LedgerEntry() { Description = string.Empty; }

    public LedgerEntry(
        Guid groupId,
        Guid memberId,
        LedgerEntryType entryType,
        decimal amountZar,
        decimal runningBalanceZar,
        string description,
        Guid? contributionId = null)
    {
        if (amountZar <= 0)
            throw new ArgumentException("Ledger entry amount must be greater than R0.00.", nameof(amountZar));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required for audit trails.", nameof(description));

        GroupId = groupId;
        MemberId = memberId;
        ContributionId = contributionId;
        EntryType = entryType;
        AmountZar = decimal.Round(amountZar, 2);
        RunningBalanceZar = decimal.Round(runningBalanceZar, 2);
        Description = description.Trim();
    }
}
