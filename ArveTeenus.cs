using System.Net.Mail;

namespace Tooded_EFCore;

public class ArveTeenus
{
    private readonly IEmailSaatja _saatja;

    public ArveTeenus(IEmailSaatja saatja) => _saatja = saatja;

    public string? SaadaArve(string saaja, string pdfFail)
    {
        string aadress = saaja.Trim();

        if (!MailAddress.TryCreate(aadress, out _))
            return "Vale e-posti aadress.";

        if (!File.Exists(pdfFail))
            return "PDF-faili ei leitud.";

        _saatja.Saada(aadress, "Arve", "Arve on manuses.", pdfFail);

        Ostukorv.Tyhjenda();
        return null;
    }
}