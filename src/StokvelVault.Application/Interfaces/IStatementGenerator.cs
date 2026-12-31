using StokvelVault.Application.DTOs;
using StokvelVault.Domain.Entities;

namespace StokvelVault.Application.Interfaces;

public interface IStatementGenerator
{
    byte[] GenerateGroupStatementPdf(GroupDetailsDto group, IReadOnlyList<LedgerEntry> entries);
}
