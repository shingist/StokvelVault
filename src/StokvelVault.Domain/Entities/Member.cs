using System.Text.RegularExpressions;

namespace StokvelVault.Domain.Entities;

public class Member
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid GroupId { get; private set; }
    public string FullName { get; private set; }
    public string PhoneNumber { get; private set; }
    public int PayoutOrderIndex { get; private set; }
    public decimal CurrentBalanceZar { get; private set; }

    private Member() { FullName = string.Empty; PhoneNumber = string.Empty; } // Required by EF Core

    internal Member(Guid groupId, string fullName, string phoneNumber, int payoutOrderIndex)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Member full name is required.", nameof(fullName));

        var normalizedPhone = NormalizeSouthAfricanPhone(phoneNumber);

        GroupId = groupId;
        FullName = fullName.Trim();
        PhoneNumber = normalizedPhone;
        PayoutOrderIndex = payoutOrderIndex;
        CurrentBalanceZar = 0.00m;
    }

    public void Credit(decimal amountZar)
    {
        if (amountZar <= 0)
            throw new ArgumentException("Credit amount must be positive.", nameof(amountZar));

        CurrentBalanceZar = decimal.Round(CurrentBalanceZar + amountZar, 2);
    }

    private static string NormalizeSouthAfricanPhone(string phone)
    {
        var cleaned = Regex.Replace(phone ?? "", @"[\s\-()]", "");
        if (cleaned.StartsWith("0") && cleaned.Length == 10)
            cleaned = "+27" + cleaned[1..];

        if (!Regex.IsMatch(cleaned, @"^\+27[6-8][0-9]{8}$"))
            throw new ArgumentException("Invalid South African mobile number. Expected format: +27821234567 or 0821234567.");

        return cleaned;
    }
}
