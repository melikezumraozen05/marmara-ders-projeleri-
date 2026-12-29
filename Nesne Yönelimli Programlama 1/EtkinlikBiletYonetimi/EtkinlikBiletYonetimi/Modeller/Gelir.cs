namespace EtkinlikBiletYonetimi.Modeller;

public readonly record struct Gelir(decimal Tutar)
{
    public static Gelir operator +(Gelir sol, Gelir sag) => new(sol.Tutar + sag.Tutar);
    public static Gelir operator -(Gelir sol, Gelir sag) => new(sol.Tutar - sag.Tutar);
    public static bool operator >(Gelir sol, Gelir sag) => sol.Tutar > sag.Tutar;
    public static bool operator <(Gelir sol, Gelir sag) => sol.Tutar < sag.Tutar;
    public static bool operator >=(Gelir sol, Gelir sag) => sol.Tutar >= sag.Tutar;
    public static bool operator <=(Gelir sol, Gelir sag) => sol.Tutar <= sag.Tutar;
}
