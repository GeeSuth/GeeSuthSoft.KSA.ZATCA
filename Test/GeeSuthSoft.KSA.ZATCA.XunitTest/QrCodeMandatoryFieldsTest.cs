using GeeSuthSoft.KSA.ZATCA.Helper;
using GeeSuthSoft.KSA.ZATCA.Xml.RootPaths;
using Xunit;

namespace GeeSuthSoft.KSA.ZATCA.XunitTest;

public class QrCodeMandatoryFieldsTest
{
    [Fact]
    public void GenerateQRCodeContent_NullInvoiceTypeCode_ThrowsArgumentExceptionNamingTheField()
    {
        var invoice = new Invoice();
        var signedUbl = new SignedUBL("hash", "props", "signature", "cert", "2024-01-01T00:00:00", "pk", "issuer", "serial");

        var ex = Assert.Throws<ArgumentException>(() => QrCodeGenerator.GenerateQRCodeContent(invoice, signedUbl));

        Assert.Contains("InvoiceTypeCode", ex.Message);
        Assert.Contains("TaxTotal[0].TaxAmount", ex.Message);
    }

    [Fact]
    public void GenerateQRCodeContent_NullInvoice_ThrowsArgumentNullException()
    {
        var signedUbl = new SignedUBL("hash", "props", "signature", "cert", "2024-01-01T00:00:00", "pk", "issuer", "serial");

        Assert.Throws<ArgumentNullException>(() => QrCodeGenerator.GenerateQRCodeContent(null!, signedUbl));
    }
}
