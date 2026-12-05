using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace NBrain.MenaEInvoice;

/// <summary>
/// Deterministic Pan-MENA E-Invoicing &amp; Exact Decimal VAT Engine by NBrain (https://nbra.in) &amp; Eng. Nadeem Mohamed Badr El-Din (https://nadeembadr.com).
/// </summary>
public static class MenaEInvoiceValidator
{
    private static readonly IReadOnlyDictionary<string, decimal> Rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
    {
        ["SA"] = 0.15m, // Saudi ZATCA
        ["EG"] = 0.14m, // Egypt ETA
        ["AE"] = 0.05m, // UAE FTA PINT AE
        ["BH"] = 0.10m, // Bahrain NBR 10%
        ["OM"] = 0.05m, // Oman OTA Fawtara
        ["JO"] = 0.16m, // Jordan ISTD JoFotara
    };

    /// <summary>
    /// Calculates exact HALF-UP VAT using IEEE-754-free C# <see cref="decimal"/> arithmetic.
    /// </summary>
    public static (decimal Net, decimal Vat, decimal Gross) CalculateVat(string countryCode, decimal netAmount)
    {
        if (!Rates.TryGetValue(countryCode.Trim(), out var rate))
            throw new ArgumentException($"Unsupported MENA country code: {countryCode}", nameof(countryCode));

        var net = decimal.Round(netAmount, 2, MidpointRounding.AwayFromZero);
        var vat = decimal.Round(net * rate, 2, MidpointRounding.AwayFromZero);
        return (net, vat, net + vat);
    }

    /// <summary>Validates a 15-digit Saudi ZATCA VAT Registration Number (3XXXXXXXXXXXXX3).</summary>
    public static bool IsValidSaudiVat(string vatNumber) =>
        Regex.IsMatch(vatNumber ?? string.Empty, @"^3\d{13}3$", RegexOptions.CultureInvariant);

    /// <summary>Validates a 15-digit UAE Federal Tax Authority TRN (100XXXXXXXXXXXX).</summary>
    public static bool IsValidUaeTrn(string trn) =>
        Regex.IsMatch(trn ?? string.Empty, @"^100\d{12}$", RegexOptions.CultureInvariant);

    /// <summary>Validates an Egypt ETA 9-digit RIN and EGS item code (EG-RIN-CODE).</summary>
    public static bool IsValidEgyptEtaEgs(string? rin, string? itemCode) =>
        rin is not null &&
        Regex.IsMatch(rin, @"^\d{9}$", RegexOptions.CultureInvariant) &&
        !string.IsNullOrEmpty(itemCode) &&
        itemCode.StartsWith($"EG-{rin}-", StringComparison.Ordinal) &&
        itemCode.Length > rin.Length + 4;

    /// <summary>Encodes Saudi ZATCA Phase 1 TLV QR payload into Base64 using UTF-8 byte lengths.</summary>
    public static string EncodeZatcaTlv(string sellerName, string vatNumber, string timestamp, decimal invoiceTotal, decimal vatTotal)
    {
        if (!IsValidSaudiVat(vatNumber))
            throw new ArgumentException("Invalid 15-digit Saudi ZATCA VAT number.", nameof(vatNumber));

        string[] fields =
        [
            sellerName,
            vatNumber,
            timestamp,
            decimal.Round(invoiceTotal, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture),
            decimal.Round(vatTotal, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture),
        ];

        using var ms = new MemoryStream();
        for (var i = 0; i < fields.Length; i++)
        {
            var utf8 = Encoding.UTF8.GetBytes(fields[i]);
            if (utf8.Length > 255)
                throw new ArgumentException($"ZATCA TLV tag {i + 1} exceeds 255 UTF-8 bytes.");
            ms.WriteByte((byte)(i + 1));
            ms.WriteByte((byte)utf8.Length);
            ms.Write(utf8, 0, utf8.Length);
        }
        return Convert.ToBase64String(ms.ToArray());
    }

    /// <summary>Decodes a Base64 Saudi ZATCA TLV QR string into a tag dictionary.</summary>
    public static IReadOnlyDictionary<byte, byte[]> DecodeZatcaTlv(string base64Payload)
    {
        var raw = Convert.FromBase64String((base64Payload ?? string.Empty).Trim());
        var result = new Dictionary<byte, byte[]>();
        var idx = 0;
        while (idx < raw.Length)
        {
            if (idx + 2 > raw.Length)
                throw new FormatException("Truncated ZATCA TLV header.");
            var tag = raw[idx];
            var len = raw[idx + 1];
            if (idx + 2 + len > raw.Length)
                throw new FormatException($"Truncated ZATCA TLV value for tag {tag}.");
            var buf = new byte[len];
            Buffer.BlockCopy(raw, idx + 2, buf, 0, len);
            result[tag] = buf;
            idx += 2 + len;
        }
        return result;
    }
}
