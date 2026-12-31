using System.Globalization;
using StokvelVault.Domain.Enums;

namespace StokvelVault.Domain.Entities;

public class Contribution
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid GroupId { get; private set; }
    public Guid MemberId { get; private set; }
    public decimal ClaimedAmountZar { get; private set; }
    public decimal? VerifiedAmountZar { get; private set; }
    public string PaymentReference { get; private set; }
    public string ProofBlobUrl { get; private set; }
    public ContributionStatus Status { get; private set; }
    public string? DisputeReason { get; private set; }
    public DateTime SubmittedAtUtc { get; private set; } = DateTime.UtcNow;
    public DateTime? ProcessedAtUtc { get; private set; }

    private Contribution() { PaymentReference = string.Empty; ProofBlobUrl = string.Empty; } // Required by EF Core

    public Contribution(Guid groupId, Guid memberId, decimal claimedAmountZar, string paymentReference, string proofBlobUrl)
    {
        if (claimedAmountZar <= 0)
            throw new ArgumentException("Contribution amount must be greater than R0.00.", nameof(claimedAmountZar));

        if (string.IsNullOrWhiteSpace(paymentReference))
            throw new ArgumentException("Payment reference is required for bank reconciliation.", nameof(paymentReference));

        if (string.IsNullOrWhiteSpace(proofBlobUrl))
            throw new ArgumentException("Proof of payment URL is required.", nameof(proofBlobUrl));

        GroupId = groupId;
        MemberId = memberId;
        ClaimedAmountZar = decimal.Round(claimedAmountZar, 2);
        PaymentReference = paymentReference.Trim().ToUpperInvariant();
        ProofBlobUrl = proofBlobUrl.Trim();
        Status = ContributionStatus.PendingVerification;
    }

    public void ReconcileWithExtractedAmount(decimal extractedAmountZar)
    {
        if (Status != ContributionStatus.PendingVerification)
            throw new InvalidOperationException("Only pending contributions can be reconciled.");

        var roundedExtracted = decimal.Round(extractedAmountZar, 2);
        VerifiedAmountZar = roundedExtracted;
        ProcessedAtUtc = DateTime.UtcNow;

        if (roundedExtracted == ClaimedAmountZar)
        {
            Status = ContributionStatus.Verified;
            DisputeReason = null;
        }
        else
        {
            Status = ContributionStatus.Disputed;
            var claimedFormatted = ClaimedAmountZar.ToString("N2", CultureInfo.InvariantCulture);
            var extractedFormatted = roundedExtracted.ToString("N2", CultureInfo.InvariantCulture);
            DisputeReason = $"Amount mismatch: Member claimed R{claimedFormatted}, but receipt shows R{extractedFormatted}.";
        }
    }
}
