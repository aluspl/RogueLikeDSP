namespace LifeLike.Game.Gfx;

/// <summary>
/// v0.23.2 (UI 3): kroje do wyboru. „Czytelna czcionka” w Ustawieniach = DefaultReadable (zmiana domyślnego kroju
/// to ta jedna linia); --font pixel|pixelify|vt323|atkinson wymusza krój (zrzuty do porównania, testy małpy).
/// Size = rozmiar fontu w pikselach UI przy skali 1, dobrany tak, żeby średnia szerokość tekstu z game.json była
/// zbliżona do pikselowego fontu (układy mieszczą się jak wcześniej), a wielkie litery i tak wyższe (≈9–10 px zamiast 7).
/// </summary>
public static class FontFaces
{
    /// <summary>Krój „czytelnej czcionki” (domyślnie na telefonie).</summary>
    public const FontFace DefaultReadable = FontFace.Atkinson;

    /// <summary>Plik fontu, rozmiar (px UI przy skali 1), wysokość wielkich liter (ułamek em) i czy oś wagi (wght) istnieje.</summary>
    public static (string Path, int Size, float Cap, bool Variable) Spec(FontFace f) => f switch
    {
        FontFace.Pixelify => ("res://assets/font/pixelify/PixelifySans-Variable.ttf", 13, 0.70f, true),
        FontFace.Vt323 => ("res://assets/font/vt323/VT323-Regular.ttf", 16, 0.56f, false),
        FontFace.Atkinson => ("res://assets/font/atkinson/AtkinsonHyperlegibleNext-Variable.ttf", 14, 0.668f, true),
        _ => ("", 0, 0f, false),
    };

    /// <summary>Nazwa z linii poleceń (--font) -> krój; false dla nieznanej.</summary>
    public static bool TryParse(string name, out FontFace face)
    {
        face = name switch
        {
            "pixel" => FontFace.Pixel,
            "pixelify" => FontFace.Pixelify,
            "vt323" => FontFace.Vt323,
            "atkinson" => FontFace.Atkinson,
            _ => (FontFace)(-1),
        };
        return (int)face >= 0;
    }
}
