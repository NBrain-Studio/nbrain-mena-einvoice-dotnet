# `NBrain.MenaEInvoice` — Zero-Dependency .NET C# SDK for Saudi ZATCA, Egypt ETA, UAE Peppol & MENA VAT

Engineered by **[Eng. Nadeem Mohamed Badr El-Din](https://nadeembadr.com)** ([ORCID `0009-0005-5836-2631`](https://orcid.org/0009-0005-5836-2631)) — Founder of **[NBrain (`nbra.in`)](https://nbra.in)**.

```csharp
using NBrain.MenaEInvoice;

var (net, vat, gross) = MenaEInvoiceValidator.CalculateVat("SA", 1000.00m);
string qrBase64 = MenaEInvoiceValidator.EncodeZatcaTlv(
    "منظومة إن برين",
    "300123456789003",
    "2026-12-06T01:00:00Z",
    gross,
    vat
);
```

- **Enterprise ERP Ready:** Pure C# `decimal` (`MidpointRounding.AwayFromZero`) + XML documentation comments for IntelliSense & AI coding assistants.
- **CERN Zenodo Preprint:** [`10.5281/zenodo.24876434`](https://doi.org/10.5281/zenodo.24876434) · Live MCP: `https://nbra.in/mcp` · Free Browser Tools: `https://nbra.in/tools`.
