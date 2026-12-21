using System.Collections.Generic;
using System.Text;
using Godot;

namespace LifeLike.Game.Gfx;

/// <summary>
/// v0.23.2 (UI 3): wektorowy krój (TTF) za API PixelFont. Metryki dopasowane do linii 16 px pikselowego fontu:
/// środek wielkich liter w tym samym miejscu (y ≈ 8,5 linii), więc tekst siedzi w wierszach, pastylkach
/// i przyciskach jak wcześniej. Glify rasteryzowane w rozdzielczości ekranu (oversampling = skala węzła razy skala
/// okna), więc ostre także w powiększonym telefonie i warstwach HUD. Cień (Ink.Edge) jak w pikselowym foncie:
/// kopia przesunięta o piksel w prawo i w dół, plus cienki obrys dla czytelności na mapie.
/// </summary>
public sealed class VectorFace
{
    private const float CapMid = 8.5f; // środek wielkich liter pikselowego fontu (wiersze 5..11 z 16)
    private const int CacheLimit = 8192;

    private readonly Font _regular;
    private readonly Font _bold;
    private readonly int _size;
    private readonly float _baseline;
    private readonly Dictionary<(string, int, bool), int> _widths = new();

    public VectorFace(FontFace face)
    {
        var (path, size, cap, regular, bold) = FontFaces.Spec(face);
        var file = GD.Load<FontFile>(path);
        _size = size;
        _baseline = CapMid + size * cap / 2f;
        _regular = regular > 0 ? Weight(file, regular) : file;
        _bold = bold > 0 ? Weight(file, bold) : new FontVariation { BaseFont = file, VariationEmbolden = 0.6f };
    }

    private static FontVariation Weight(FontFile file, int wght) => new()
    {
        BaseFont = file,
        VariationOpentype = new Godot.Collections.Dictionary { [TextServerManager.GetPrimaryInterface().NameToTag("weight")] = wght },
    };

    public bool Has(char c) => _regular.HasChar(c);

    /// <summary>Zamienia znaki spoza kroju na odpowiedniki z mapy (jak pikselowy font) albo „?”.</summary>
    public string Normalize(string s, IReadOnlyDictionary<char, string> fallback)
    {
        if (string.IsNullOrEmpty(s)) return "";
        StringBuilder sb = null;
        for (var i = 0; i < s.Length; i++)
        {
            var c = s[i];
            if (c != '\n' && (c == ' ' || Has(c)))
            {
                sb?.Append(c);
                continue;
            }
            sb ??= new StringBuilder(s, 0, i, s.Length + 8);
            sb.Append(fallback.TryGetValue(c, out var f) ? f : "?");
        }
        return sb?.ToString() ?? s;
    }

    private int PxSize(float scale) => Mathf.Max(1, Mathf.RoundToInt(_size * scale));

    /// <summary>Szerokość tekstu (już znormalizowanego) w pikselach UI.</summary>
    public int Measure(string s, float scale, bool bold)
    {
        if (s.Length == 0) return 0;
        var px = PxSize(scale);
        var key = (s, px, bold);
        if (_widths.TryGetValue(key, out var w)) return w;
        if (_widths.Count > CacheLimit) _widths.Clear();
        w = Mathf.CeilToInt((bold ? _bold : _regular).GetStringSize(s, HorizontalAlignment.Left, -1, px).X);
        _widths[key] = w;
        return w;
    }

    /// <summary>Rysuje linię (pos = lewy górny róg linii 16·scale, x już po wyrównaniu); tekst znormalizowany.</summary>
    public void Draw(CanvasItem ci, float x, float y, string s, Ink ink, float scale, bool bold)
    {
        if (s.Length == 0) return;
        var font = bold ? _bold : _regular;
        var px = PxSize(scale);
        var over = ci.IsInsideTree() ? Mathf.Abs(ci.GetGlobalTransformWithCanvas().Scale.X) * Layout.ContentScale : Layout.ContentScale;
        over = Mathf.Max(1f, over);
        var at = new Vector2(x, Mathf.Round((y + _baseline * scale) * over) / over);
        if (ink.Edge.A > 0.01f)
        {
            var d = Mathf.Max(1f / over, Mathf.Round(scale * over) / over);
            var outline = Mathf.Max(1, Mathf.RoundToInt(px / 8f));
            ci.DrawStringOutline(font, at + new Vector2(d, d), s, HorizontalAlignment.Left, -1, px, outline, ink.Edge,
                TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, over);
            ci.DrawString(font, at + new Vector2(d, d), s, HorizontalAlignment.Left, -1, px, ink.Edge,
                TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, over);
        }
        ci.DrawString(font, at, s, HorizontalAlignment.Left, -1, px, ink.Fill,
            TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, over);
    }
}
