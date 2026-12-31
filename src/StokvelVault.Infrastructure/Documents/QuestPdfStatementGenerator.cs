using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using StokvelVault.Application.DTOs;
using StokvelVault.Application.Interfaces;
using StokvelVault.Domain.Entities;

namespace StokvelVault.Infrastructure.Documents;

public class QuestPdfStatementGenerator : IStatementGenerator
{
    public byte[] GenerateGroupStatementPdf(GroupDetailsDto group, IReadOnlyList<LedgerEntry> entries)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var totalFormatted = group.TotalPoolBalanceZar.ToString("N2", CultureInfo.InvariantCulture);
        var targetFormatted = group.MonthlyTargetZar.ToString("N2", CultureInfo.InvariantCulture);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(35);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Text("STOKVELVAULT - OFFICIAL GROUP STATEMENT")
                        .FontSize(16).Bold().FontColor(Colors.Green.Darken3);
                    col.Item().Text($"{group.Name} | Payout Day: {group.PayoutDayOfMonth}th of every month")
                        .FontSize(11).FontColor(Colors.Grey.Darken2);
                    col.Item().PaddingTop(4).Text($"Generated (UTC): {DateTime.UtcNow:yyyy-MM-dd HH:mm} | Monthly Target: R {targetFormatted} | Total Pool Balance: R {totalFormatted}")
                        .Bold();
                    col.Item().PaddingVertical(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                });

                page.Content().Column(col =>
                {
                    col.Item().PaddingBottom(6).Text("1. Member Balances & Payout Rotation").FontSize(12).Bold();

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(50);
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Green.Lighten4).Padding(5).Text("Order").Bold();
                            header.Cell().Background(Colors.Green.Lighten4).Padding(5).Text("Member Name").Bold();
                            header.Cell().Background(Colors.Green.Lighten4).Padding(5).Text("Mobile (+27)").Bold();
                            header.Cell().Background(Colors.Green.Lighten4).Padding(5).AlignRight().Text("Balance (ZAR)").Bold();
                        });

                        foreach (var m in group.Members)
                        {
                            var bal = m.CurrentBalanceZar.ToString("N2", CultureInfo.InvariantCulture);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text($"#{m.PayoutOrderIndex}");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(m.FullName);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(m.PhoneNumber);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).AlignRight().Text($"R {bal}");
                        }
                    });

                    col.Item().PaddingTop(18).PaddingBottom(6).Text("2. Immutable Ledger Audit Trail").FontSize(12).Bold();

                    if (entries.Count == 0)
                    {
                        col.Item().Text("No verified ledger entries recorded yet.").Italic().FontColor(Colors.Grey.Darken1);
                    }
                    else
                    {
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(4);
                                columns.RelativeColumn(1.5f);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Date (UTC)").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Description").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Type").Bold();
                                header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight().Text("Amount (ZAR)").Bold();
                            });

                            foreach (var e in entries)
                            {
                                var amt = e.AmountZar.ToString("N2", CultureInfo.InvariantCulture);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(e.RecordedAtUtc.ToString("yyyy-MM-dd"));
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(e.Description);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(e.EntryType.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).AlignRight().Text($"R {amt}");
                            }
                        });
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("StokvelVault Ledger API - Verified Audit Statement - Page ");
                    x.CurrentPageNumber();
                });
            });
        }).GeneratePdf();
    }
}
