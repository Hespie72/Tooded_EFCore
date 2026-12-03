namespace Tooded_EFCore;

public static class Ostukorv
{
    private static readonly List<OstukorviRida> read = new();

    public static IReadOnlyList<OstukorviRida> Ridad { get; } =
        read.AsReadOnly();

    public static decimal Kokku => read.Sum(r => r.Summa);

    public static long Versioon { get; private set; }

    public static void Lisa(Toode toode, int kogus)
    {
        if (kogus <= 0)
            throw new ArgumentOutOfRangeException(nameof(kogus));

        var rida = read.FirstOrDefault(r => r.Toode.Id == toode.Id);

        if (rida == null)
        {
            read.Add(new OstukorviRida { Toode = toode, Kogus = kogus });
        }
        else
        {
            rida.Kogus = checked(rida.Kogus + kogus);
            rida.Toode = toode;
        }

        Versioon++;
    }

    public static void SeaKogus(int indeks, int kogus)
    {
        if (kogus <= 0)
            read.RemoveAt(indeks);
        else
            read[indeks].Kogus = kogus;

        Versioon++;
    }

    public static void Tyhjenda()
    {
        read.Clear();
        Versioon++;
    }
}