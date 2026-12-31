using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StokvelVault.Application.DTOs;
using StokvelVault.Application.Services;
using StokvelVault.Domain.Enums;
using StokvelVault.Infrastructure.Persistence;

namespace StokvelVault.UnitTests;

public class StokvelLedgerServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly StokvelDbContext _db;
    private readonly StokvelLedgerService _service;

    public StokvelLedgerServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<StokvelDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new StokvelDbContext(options);
        _db.Database.EnsureCreated();
        _service = new StokvelLedgerService(_db);
    }

    [Fact]
    public async Task ReconcileContributionAsync_WhenReceiptMatches_CreditsMemberAndWritesLedgerEntry()
    {
        // Arrange
        var group = await _service.CreateGroupAsync(new CreateGroupRequest("Dobsonville Christmas Club", 2000.00m, 25));
        var member = await _service.AddMemberAsync(group.Id, new AddMemberRequest("Nomsa Dlamini", "0831234567"));
        var contribution = await _service.LogContributionAsync(
            group.Id,
            new LogContributionRequest(member.Id, 2000.00m, "NEDBANK-DEC-01", "https://windows.net"));

        // Act
        var reconciled = await _service.ReconcileContributionAsync(contribution.Id, 2000.00m);

        // Assert
        Assert.Equal("Verified", reconciled.Status);

        var updatedGroup = _service.GetGroupById(group.Id)!;
        Assert.Equal(2000.00m, updatedGroup.TotalPoolBalanceZar);
        Assert.Equal(2000.00m, updatedGroup.Members.Single().CurrentBalanceZar);

        var ledgerEntries = _service.GetGroupLedgerEntries(group.Id);
        Assert.Single(ledgerEntries);
        Assert.Equal(LedgerEntryType.Credit, ledgerEntries[0].EntryType);
        Assert.Equal(2000.00m, ledgerEntries[0].AmountZar);
    }

    [Fact]
    public async Task ReconcileContributionAsync_WhenReceiptShort_DisputesContributionAndDoesNotCreditBalance()
    {
        // Arrange
        var group = await _service.CreateGroupAsync(new CreateGroupRequest("Protea Glen Grocery Club", 1000.00m, 20));
        var member = await _service.AddMemberAsync(group.Id, new AddMemberRequest("Bongani Zulu", "0729876543"));
        var contribution = await _service.LogContributionAsync(
            group.Id,
            new LogContributionRequest(member.Id, 1000.00m, "ABSA-DEC-02", "https://windows.net"));

        // Act
        var reconciled = await _service.ReconcileContributionAsync(contribution.Id, 850.00m);

        // Assert
        Assert.Equal("Disputed", reconciled.Status);
        Assert.Contains("R1,000.00", reconciled.DisputeReason);
        Assert.Contains("R850.00", reconciled.DisputeReason);

        var updatedGroup = _service.GetGroupById(group.Id)!;
        Assert.Equal(0.00m, updatedGroup.TotalPoolBalanceZar);
        Assert.Empty(_service.GetGroupLedgerEntries(group.Id));
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}
