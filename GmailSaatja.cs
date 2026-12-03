using System.Net;
using System.Net.Mail;

namespace Tooded_EFCore;

public class GmailSaatja : IEmailSaatja
{
    private readonly string _saatja;
    private readonly string _parool;

    public GmailSaatja(string saatja, string parool)
    {
        _saatja = saatja;
        _parool = parool;
    }

    public void Saada(string saaja, string teema, string sisu, string manusFail)
    {
        using var kiri = new MailMessage(_saatja, saaja, teema, sisu);
        kiri.Attachments.Add(new Attachment(manusFail));

        using var smtp = new SmtpClient("smtp.gmail.com", 587)
        {
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(_saatja, _parool),
            EnableSsl = true,
            Timeout = 60000
        };

        smtp.Send(kiri);
    }
}