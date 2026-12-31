using Microsoft.EntityFrameworkCore;
using StokvelVault.Application.Interfaces;
using StokvelVault.Domain.Entities;

namespace StokvelVault.Infrastructure.Persistence;

public class StokvelDbContext : DbContext, IStokvelDbContext
{
    public StokvelDbContext(DbContextOptions<StokvelDbContext> options) : base(options)
    {
    }

    public DbSet<StokvelGroup> StokvelGroups => Set<StokvelGroup>();
    public DbSet<Member> MembersSet => Set<Member>();
    public DbSet<Contribution> ContributionsSet => Set<Contribution>();
    public DbSet<LedgerEntry> LedgerEntriesSet => Set<LedgerEntry>();

    public IQueryable<StokvelGroup> Groups => StokvelGroups.Include(g => g.Members);
    public IQueryable<Member> Members => MembersSet;
    public IQueryable<Contribution> Contributions => ContributionsSet;
    public IQueryable<LedgerEntry> LedgerEntries => LedgerEntriesSet;

    public void AddGroup(StokvelGroup group) => StokvelGroups.Add(group);
    public void AddMember(Member member) => MembersSet.Add(member);
    public void AddContribution(Contribution contribution) => ContributionsSet.Add(contribution);
    public void AddLedgerEntry(LedgerEntry entry) => LedgerEntriesSet.Add(entry);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StokvelGroup>(entity =>
        {
            entity.HasKey(g => g.Id);
            entity.Property(g => g.Name).IsRequired().HasMaxLength(150);
            entity.Property(g => g.MonthlyTargetZar).HasPrecision(18, 2);

            entity.HasMany(g => g.Members)
                  .WithOne()
                  .HasForeignKey(m => m.GroupId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.Navigation(g => g.Members).UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.FullName).IsRequired().HasMaxLength(120);
            entity.Property(m => m.PhoneNumber).IsRequired().HasMaxLength(20);
            entity.Property(m => m.CurrentBalanceZar).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Contribution>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.ClaimedAmountZar).HasPrecision(18, 2);
            entity.Property(c => c.VerifiedAmountZar).HasPrecision(18, 2);
            entity.Property(c => c.PaymentReference).IsRequired().HasMaxLength(100);
            entity.Property(c => c.ProofBlobUrl).IsRequired().HasMaxLength(500);
            entity.Property(c => c.Status).HasConversion<string>().HasMaxLength(30);
        });

        modelBuilder.Entity<LedgerEntry>(entity =>
        {
            entity.HasKey(l => l.Id);
            entity.Property(l => l.AmountZar).HasPrecision(18, 2);
            entity.Property(l => l.RunningBalanceZar).HasPrecision(18, 2);
            entity.Property(l => l.EntryType).HasConversion<string>().HasMaxLength(20);
            entity.Property(l => l.Description).IsRequired().HasMaxLength(250);
        });
    }
}
