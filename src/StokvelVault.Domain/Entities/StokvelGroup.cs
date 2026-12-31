namespace StokvelVault.Domain.Entities;

public class StokvelGroup
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; }
    public decimal MonthlyTargetZar { get; private set; }
    public int PayoutDayOfMonth { get; private set; }
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

    private readonly List<Member> _members = new();
    public IReadOnlyCollection<Member> Members => _members.AsReadOnly();

    private StokvelGroup() { Name = string.Empty; } // Required by EF Core

    public StokvelGroup(string name, decimal monthlyTargetZar, int payoutDayOfMonth)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Stokvel group name is required.", nameof(name));

        if (monthlyTargetZar <= 0)
            throw new ArgumentException("Monthly target must be greater than R0.00.", nameof(monthlyTargetZar));

        if (payoutDayOfMonth is < 1 or > 28)
            throw new ArgumentException("Payout day must be between 1 and 28 to avoid February calendar issues.", nameof(payoutDayOfMonth));

        Name = name.Trim();
        MonthlyTargetZar = decimal.Round(monthlyTargetZar, 2);
        PayoutDayOfMonth = payoutDayOfMonth;
    }

    public Member AddMember(string fullName, string southAfricanPhone)
    {
        var nextOrder = _members.Count + 1;
        var member = new Member(Id, fullName, southAfricanPhone, nextOrder);
        _members.Add(member);
        return member;
    }
}
