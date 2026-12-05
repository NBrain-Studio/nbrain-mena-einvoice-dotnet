using System.Text;
using NBrain.MenaEInvoice;

var (net, vat, gross) = MenaEInvoiceValidator.CalculateVat("SA", 1000.00m);
if (vat != 150.00m || gross != 1150.00m) throw new Exception("SA VAT failed");

var (_, bhVat, bhGross) = MenaEInvoiceValidator.CalculateVat("BH", 200.00m);
if (bhVat != 20.00m || bhGross != 220.00m) throw new Exception("BH 10% VAT failed");

var b64 = MenaEInvoiceValidator.EncodeZatcaTlv("منظومة إن برين", "300123456789003", "2026-12-06T01:00:00Z", gross, vat);
var tags = MenaEInvoiceValidator.DecodeZatcaTlv(b64);
if (Encoding.UTF8.GetString(tags[1]) != "منظومة إن برين") throw new Exception("Arabic UTF-8 TLV roundtrip failed");
if (!MenaEInvoiceValidator.IsValidUaeTrn("100123456789012")) throw new Exception("UAE TRN check failed");
if (!MenaEInvoiceValidator.IsValidEgyptEtaEgs("123456789", "EG-123456789-SAS01")) throw new Exception("Egypt ETA EGS failed");

Console.WriteLine("DOTNET_ALL_TESTS_PASSED");
