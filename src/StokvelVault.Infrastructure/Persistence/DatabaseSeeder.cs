using Microsoft.EntityFrameworkCore;
using StokvelVault.Domain.Entities;
using StokvelVault.Domain.Enums;

namespace StokvelVault.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(StokvelDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.StokvelGroups.AnyAsync())
            return;

        var sowetoGroup = new StokvelGroup("Tshepisong & Soweto Grocery Stokvel", 1500.00m, 25);
        var thabo = sowetoGroup.AddMember("Thabo Mokoena", "0824567890");
        var lerato = sowetoGroup.AddMember("Lerato Ndlovu", "0739876543");
        var sipho = sowetoGroup.AddMember("Sipho Khumalo", "0612345678");

        var verifiedContribution = new Contribution(
            sowetoGroup.Id,
            thabo.Id,
            1500.00m,
            "CAPITEC-STOKVEL-001",
            "https://windows.net");
        verifiedContribution.ReconcileWithExtractedAmount(1500.00m);
        thabo.Credit(1500.00m);

        var ledgerEntry = new LedgerEntry(
            sowetoGroup.Id,
            thabo.Id,
            LedgerEntryType.Credit,
            1500.00m,
            thabo.CurrentBalanceZar,
            "Verified contribution (CAPITEC-STOKVEL-001)",
            verifiedContribution.Id);

        var disputedContribution = new Contribution(
            sowetoGroup.Id,
            lerato.Id,
            1500.00m,
            "FNB-STOKVEL-002",
            "https://windows.net");
        disputedContribution.ReconcileWithExtractedAmount(1250.00m);

        db.StokvelGroups.Add(sowetoGroup);
        db.ContributionsSet.AddRange(verifiedContribution, disputedContribution);
        db.LedgerEntriesSet.Add(ledgerEntry);

        await db.SaveChangesAsync();
    }
}
