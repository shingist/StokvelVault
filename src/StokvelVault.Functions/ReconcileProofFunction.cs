using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using StokvelVault.Application.Interfaces;
using StokvelVault.Application.Services;

namespace StokvelVault.Functions;

public class ReconcileProofFunction
{
    private readonly StokvelLedgerService _ledgerService;
    private readonly IReceiptOcrService _ocrService;
    private readonly ILogger<ReconcileProofFunction> _logger;

    public ReconcileProofFunction(
        StokvelLedgerService ledgerService,
        IReceiptOcrService ocrService,
        ILogger<ReconcileProofFunction> logger)
    {
        _ledgerService = ledgerService;
        _ocrService = ocrService;
        _logger = logger;
    }

    [Function(nameof(ReconcileProofFunction))]
    public async Task Run(
        [BlobTrigger("proofs-of-payment/{name}", Connection = "AzureWebJobsStorage")] Stream blobStream,
        string name,
        CancellationToken ct)
    {
        _logger.LogInformation("Processing uploaded proof of payment: {BlobName}", name);

        var fileNameWithoutExt = Path.GetFileNameWithoutExtension(name);
        if (!Guid.TryParse(fileNameWithoutExt, out var contributionId))
        {
            _logger.LogWarning("Skipping blob {BlobName}: filename is not a valid Contribution GUID.", name);
            return;
        }

        var extractedAmount = await _ocrService.ExtractTotalAmountZarAsync(blobStream, ct);
        if (extractedAmount is null)
        {
            _logger.LogWarning("Could not extract a ZAR total from receipt {BlobName}. Flagging for manual review.", name);
            return;
        }

        var result = await _ledgerService.ReconcileContributionAsync(contributionId, extractedAmount.Value, ct);
        _logger.LogInformation(
            "Reconciled contribution {ContributionId} -> Status: {Status} (Verified: R{Amount})",
            contributionId,
            result.Status,
            result.VerifiedAmountZar);
    }
}
