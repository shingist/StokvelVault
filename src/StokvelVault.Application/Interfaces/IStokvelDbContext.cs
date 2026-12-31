using StokvelVault.Domain.Entities;

namespace StokvelVault.Application.Interfaces;

public interface IStokvelDbContext
{
    IQueryable<StokvelGroup> Groups { get; }
    IQueryable<Member> Members { get; }
    IQueryable<Contribution> Contributions { get; }
    IQueryable<LedgerEntry> LedgerEntries { get; }

    void AddGroup(StokvelGroup group);
    void AddMember(Member member);
    void AddContribution(Contribution contribution);
    void AddLedgerEntry(LedgerEntry entry);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
