using StokvelVault.Domain.Entities;
using StokvelVault.Domain.Enums;

namespace StokvelVault.UnitTests;

public class StokvelDomainTests
{
    [Fact]
    public void AddMember_WithLocalZeroPrefixPhone_NormalizesToPlus27()
    {
        var group = new StokvelGroup("Soweto Grocery Stokvel", 1500.00m, 25);

        var member = group.AddMember("Thabo Mokoena", "082 456 7890");

        Assert.Equal("+27824567890", member.PhoneNumber);
        Assert.Equal(1, member.PayoutOrderIndex);
        Assert.Equal(0.00m, member.CurrentBalanceZar);
    }

    [Theory]
    [InlineData("12345")]
    [InlineData("+447911123456")]
    [InlineData("0112345678")]
    [InlineData("")]
    public void AddMember_WithInvalidSouthAfricanMobile_ThrowsArgumentException(string invalidPhone)
    {
        var group = new StokvelGroup("Midrand Burial Society", 500.00m, 15);

        Assert.Throws<ArgumentException>(() => group.AddMember("Lerato Ndlovu", invalidPhone));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(29)]
    [InlineData(31)]
    public void CreateGroup_WithInvalidPayoutDay_ThrowsArgumentException(int invalidDay)
    {
        Assert.Throws<ArgumentException>(() =>
            new StokvelGroup("Tshepisong Savings Club", 1000.00m, invalidDay));
    }

    [Fact]
    public void ReconcileWithExtractedAmount_WhenReceiptMatchesClaim_MarksContributionVerified()
    {
        var contribution = new Contribution(
            Guid.NewGuid(),
            Guid.NewGuid(),
            1500.00m,
            "STOKVEL-JAN-01",
            "https://windows.net");

        contribution.ReconcileWithExtractedAmount(1500.00m);

        Assert.Equal(ContributionStatus.Verified, contribution.Status);
        Assert.Equal(1500.00m, contribution.VerifiedAmountZar);
        Assert.Null(contribution.DisputeReason);
        Assert.NotNull(contribution.ProcessedAtUtc);
    }

    [Fact]
    public void ReconcileWithExtractedAmount_WhenReceiptDiffersFromClaim_MarksContributionDisputed()
    {
        var contribution = new Contribution(
            Guid.NewGuid(),
            Guid.NewGuid(),
            1500.00m,
            "STOKVEL-JAN-02",
            "https://windows.net");

        contribution.ReconcileWithExtractedAmount(1200.00m);

        Assert.Equal(ContributionStatus.Disputed, contribution.Status);
        Assert.Equal(1200.00m, contribution.VerifiedAmountZar);
        Assert.Contains("R1,500.00", contribution.DisputeReason);
        Assert.Contains("R1,200.00", contribution.DisputeReason);
    }

    [Fact]
    public void MemberCredit_AddsAmountAndRoundsToTwoDecimalPlaces()
    {
        var group = new StokvelGroup("Orlando East Investment Club", 2000.00m, 28);
        var member = group.AddMember("Sipho Khumalo", "+27719876543");

        member.Credit(1000.50m);
        member.Credit(999.50m);

        Assert.Equal(2000.00m, member.CurrentBalanceZar);
    }
}
