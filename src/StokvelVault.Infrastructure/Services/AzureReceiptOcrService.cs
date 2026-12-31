using Azure;
using Azure.AI.FormRecognizer.DocumentAnalysis;
using StokvelVault.Application.Interfaces;

namespace StokvelVault.Infrastructure.Services;

public class AzureReceiptOcrService : IReceiptOcrService
{
    private readonly DocumentAnalysisClient _client;

    public AzureReceiptOcrService(string endpoint, string apiKey)
    {
        _client = new DocumentAnalysisClient(new Uri(endpoint), new AzureKeyCredential(apiKey));
    }

    public async Task<decimal?> ExtractTotalAmountZarAsync(Stream receiptStream, CancellationToken ct = default)
    {
        // Uses Azure AI Document Intelligence's prebuilt receipt/invoice model
        var operation = await _client.AnalyzeDocumentAsync(
            WaitUntil.Completed,
            "prebuilt-receipt",
            receiptStream,
            cancellationToken: ct);

        var receipt = operation.Value.Documents.FirstOrDefault();
        if (receipt is not null &&
            receipt.Fields.TryGetValue("Total", out var totalField) &&
            totalField.FieldType == DocumentFieldType.Currency)
        {
            return (decimal)totalField.Value.AsCurrency().Amount;
        }

        return null;
    }
}
