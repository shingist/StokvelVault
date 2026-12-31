using System;
using System.Collections.Generic;
using System.Text;

namespace StokvelVault.Application.Interfaces
{
    public interface IReceiptOcrService
    {
        Task<decimal?> ExtractTotalAmountZarAsync(Stream receiptStream, CancellationToken ct = default);
    }
}
