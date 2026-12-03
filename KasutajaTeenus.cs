namespace Tooded_EFCore;

public class KasutajaTeenus
{
    private readonly ToodedContext _db;

    public KasutajaTeenus(ToodedContext db) => _db = db;

    public Kasutaja? LogiSisse(string email, string parool)
    {
        string puhas = email.Trim().ToLower();
        var kasutaja = _db.Kasutajad.FirstOrDefault(k => k.Email == puhas);

        if (kasutaja == null ||
            !PasswordHelper.Verify(parool, kasutaja.ParoolHash))
        {
            return null;
        }

        return kasutaja;
    }
}