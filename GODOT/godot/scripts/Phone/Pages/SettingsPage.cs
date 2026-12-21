using System;
using System.Collections.Generic;
using Godot;
using LifeLike.Game.Audio;
using LifeLike.Game.Gfx;
using LifeLike.Game.Input;
using LifeLike.Core;
using LifeLike.Core.Data;
using LifeLike.Game.Settings;

namespace LifeLike.Game.Phone.Pages;

/// <summary>
/// Ustawienia w stylu aplikacji PlanBudowlany (klucz w rogu ekranu, Esc): głośność muzyki i dźwięków, wibracje,
/// sterowanie dotykiem (gesty + pasek / gałka), ręka paska akcji, wielkość tekstu, Jak grać, w trakcie budowy
/// Zapisz i wyjdź oraz Porzuć budowę (z potwierdzeniem), wersja gry i link planbudowlany.online. v0.21.53: Filtr ekranu
/// (lewo/prawo – kolejny odblokowany, Spacja – lista filtrów); gdy wiersze się nie mieszczą – jedna przewijana lista.
/// v0.21.54: Widok mapy (Płaski / 3/4) i Efekty świetlne (wł. / wył.) – zmiana od razu widoczna na mapie.
/// v0.23.2 (UI 3): Czcionka (Czytelna / Pikselowa) – od razu cały interfejs.
/// Strzałki: wiersz i wartość, Spacja: wykonaj; dotyk: wiersz albo przyciski -/+. Otwarcie nie zużywa tury.
/// </summary>
public sealed class SettingsPage : PhonePage
{
    public const string Url = "https://planbudowlany.online";
    private const int Minus = 100, Plus = 200;

    private readonly bool _inRun;
    private readonly string _version;
    private readonly GameData _d;
    private readonly Profile _p;
    private int _top;
    private readonly List<SettingsRow> _rows = new();
    private int _sel;
    private bool _confirm;

    public SettingsPage(bool inRun, string version, GameData d = null, Profile p = null)
    {
        _inRun = inRun;
        _version = version;
        _d = d;
        _p = p;
        _rows.AddRange([SettingsRow.Music, SettingsRow.Sound, SettingsRow.Vibration, SettingsRow.Controls, SettingsRow.Hand, SettingsRow.Text]);
        if (d is not null) _rows.Add(SettingsRow.Filter); // v0.21.53: filtr ekranu
        _rows.AddRange([SettingsRow.View, SettingsRow.Lights]); // v0.21.54: widok mapy i efekty świetlne
        _rows.Add(SettingsRow.Font); // v0.23.2 (UI 3): czcionka
        _rows.Add(SettingsRow.Language); // v0.21.53 cz. 2 (#40): Polski / English
        _rows.Add(SettingsRow.Help);
        if (inRun) _rows.AddRange([SettingsRow.SaveExit, SettingsRow.Abandon]);
        _rows.Add(SettingsRow.Link);
    }

    /// <summary>Jak grać, Zapisz i wyjdź, Porzuć budowę - wykonuje ekran ustawień.</summary>
    public Action<SettingsRow> OnAction;

    public override string Title => Loc.T("ustawienia");
    public override string Sub => _version;
    public override string Hint => Loc.T("strzalki_wybor_i_wartosc");
    public override bool Closable => true;

    public SettingsRow Selected => _rows[_sel];

    /// <summary>Zaznacza wiersz (powrót z listy filtrów).</summary>
    public void SelectRow(SettingsRow row) => _sel = Math.Max(0, _rows.IndexOf(row));

    public override bool Input(InputCmd e)
    {
        var v = e.VDir;
        if (v != 0)
        {
            _sel = (_sel + v + _rows.Count) % _rows.Count;
            _confirm = false;
            Sfx.Play("menu");
            return true;
        }
        var h = e.HDir;
        if (h != 0)
        {
            Change(Selected, h);
            return true;
        }
        if (!e.Is(GameAction.A)) return false;
        Activate(Selected);
        return true;
    }

    public override bool TapRow(int index)
    {
        if (index >= Plus) Change(_rows[index - Plus], 1);
        else if (index >= Minus) Change(_rows[index - Minus], -1);
        else
        {
            if (_sel != index) _confirm = false;
            _sel = index;
            Activate(Selected);
        }
        return true;
    }

    /// <summary>Strzałka w lewo/prawo albo -/+: głośność o krok, przełączniki w obie strony.</summary>
    public void Change(SettingsRow row, int d)
    {
        switch (row)
        {
            case SettingsRow.Music:
                GameSettings.Music = Mathf.Clamp(GameSettings.Music + d, 0, GameSettings.VolumeSteps);
                break;
            case SettingsRow.Sound:
                GameSettings.Sound = Mathf.Clamp(GameSettings.Sound + d, 0, GameSettings.VolumeSteps);
                break;
            case SettingsRow.Vibration:
            case SettingsRow.Controls:
            case SettingsRow.Hand:
            case SettingsRow.Text:
            case SettingsRow.Language:
            case SettingsRow.View:
            case SettingsRow.Lights:
            case SettingsRow.Font:
                Toggle(row);
                return;
            case SettingsRow.Filter: // lewo/prawo: kolejny odblokowany filtr
                ScreenFilter.Select(_d, ScreenFilters.Next(_d, _p, ScreenFilter.Resolve(_d, _p), d));
                Sfx.Play("menu");
                Redraw();
                return;
            default:
                return;
        }
        GameSettings.Save();
        Sfx.Play("menu");
        Redraw();
    }

    private void Toggle(SettingsRow row)
    {
        switch (row)
        {
            case SettingsRow.Vibration:
                GameSettings.Vibration = !GameSettings.Vibration;
                if (GameSettings.Vibration) Haptics.Pulse(40);
                break;
            case SettingsRow.Controls:
                GameSettings.Controls = GameSettings.Controls == ControlScheme.Swipe ? ControlScheme.Joystick : ControlScheme.Swipe;
                break;
            case SettingsRow.Hand:
                GameSettings.LeftHanded = !GameSettings.LeftHanded;
                break;
            case SettingsRow.Text:
                GameSettings.LargeText = !GameSettings.LargeText;
                break;
            case SettingsRow.View: // v0.21.54: mapa przerysowuje się od razu (WorldView.Reproject)
                GameSettings.ThreeQuarter = !GameSettings.ThreeQuarter;
                break;
            case SettingsRow.Lights:
                GameSettings.Lights = !GameSettings.Lights;
                break;
            case SettingsRow.Font: // wybór gracza zastępuje domyślny (czytelna na dotyku); widoki przerysowują się od razu
                GameSettings.Font = PixelFont.Face != FontFace.Pixel ? "pixel" : "readable"; // wg kroju na ekranie (też po --font)
                PixelFont.Use(GameSettings.ReadableFont ? FontFaces.DefaultReadable : FontFace.Pixel);
                Layout.NotifyChanged();
                break;
            case SettingsRow.Language: // teksty interfejsu od razu, dane gry (nazwy, opisy) po powrocie na tytuł
                Loc.English = !Loc.English;
                GameSettings.Language = Loc.Code;
                break;
        }
        GameSettings.Save();
        Sfx.Play("menu");
        Redraw();
    }

    private void Activate(SettingsRow row)
    {
        switch (row)
        {
            case SettingsRow.Music:
            case SettingsRow.Sound:
                var cur = row == SettingsRow.Music ? GameSettings.Music : GameSettings.Sound;
                Change(row, cur >= GameSettings.VolumeSteps ? -GameSettings.VolumeSteps : 1); // Spacja: +1, po maksimum od zera
                return;
            case SettingsRow.Link:
                LifeLike.Game.Session.ExternalLinks.Open(Url);
                return;
            case SettingsRow.Abandon when !_confirm:
                _confirm = true;
                Sfx.Play("hurt", 0.4f);
                Redraw();
                return;
            case SettingsRow.Help:
            case SettingsRow.Filter:
            case SettingsRow.SaveExit:
            case SettingsRow.Abandon:
                _confirm = false;
                OnAction?.Invoke(row);
                return;
            default:
                Toggle(row);
                return;
        }
    }

    public override void Draw(PhonePainter p)
    {
        var rh = PhonePainter.RowH;
        if (3 * rh + _rows.Count * rh + 4 * 8 + 3 * 4 > p.Bottom - p.Top) // za mało miejsca (poziomo w budowie): jedna przewijana lista
        {
            // v0.22.0 (UX A): także tu nagłówki grup (Dźwięk / Sterowanie / Gra) – wpis -1..-3 = nagłówek, inaczej wiersz
            var entries = new List<int> { -1, 0, 1, 2, -2, 3, 4, 5, -3 };
            for (var i = 6; i < _rows.Count; i++) entries.Add(i);
            var window = Math.Max(3, (int)((p.Bottom - p.Top - 8) / rh) - 1);
            var at = entries.IndexOf(_sel);
            if (at - 1 < _top) _top = Math.Max(0, at - 1); // nagłówek nad pierwszym wierszem grupy też widoczny
            if (at >= _top + window) _top = at - window + 1;
            _top = Math.Clamp(_top, 0, Math.Max(0, entries.Count - window));
            var sy = p.Top;
            var end = Math.Min(entries.Count, _top + window);
            for (var k = _top; k < end;)
            {
                if (entries[k] < 0)
                {
                    sy = p.Section(sy, entries[k] == -1 ? Loc.T("dzwiek") : entries[k] == -2 ? Loc.T("sterowanie_2") : Loc.T("gra"));
                    k++;
                    continue;
                }
                var from = entries[k];
                var count = 0;
                while (k < end && entries[k] >= 0 && (count == 0 || entries[k] == from + count)) { count++; k++; }
                sy = Group(p, sy, from, count) + 4;
            }
            return;
        }
        var y = p.Section(p.Top, Loc.T("dzwiek"));
        y = Group(p, y, 0, 3) + 4;
        y = p.Section(y, Loc.T("sterowanie_2"));
        y = Group(p, y, 3, 3) + 4;
        y = p.Section(y, Loc.T("gra"));
        var n = _rows.Count - 7;
        y = Group(p, y, 6, n) + 4;
        Group(p, y, _rows.Count - 1, 1);
    }

    private float Group(PhonePainter p, float y, int from, int count) => DrawRows(p, p.Card(y, count), from, count);

    private float DrawRows(PhonePainter p, Rect2 card, int from, int count)
    {
        var tx = p.TextX(card);
        var right = card.End.X - 6;
        for (var k = 0; k < count; k++)
        {
            var i = from + k;
            var row = _rows[i];
            var ry = p.RowY(card, k);
            var sel = i == _sel;
            if (sel) p.Selected(card, k);
            else if (k > 0) p.Divider(card, k);
            var ink = sel ? Ink.Brand : Ink.Dark;
            switch (row)
            {
                case SettingsRow.Music:
                case SettingsRow.Sound:
                {
                    var val = row == SettingsRow.Music ? GameSettings.Music : GameSettings.Sound;
                    var plus = p.Pill(right, ry, "+", PillKind.Group);
                    var bw = Mathf.Min(90, (right - tx) * 0.35f);
                    var barX = right - plus - 6 - bw;
                    p.Bar(barX, ry, bw, val, GameSettings.VolumeSteps, Pal.Brand);
                    var minusR = barX - 6;
                    var minus = p.Pill(minusR, ry, "-", PillKind.Group);
                    p.Hit(new Rect2(right - plus - 10, ry - 4, plus + 16, PhonePainter.RowH + 8), Plus + i);
                    p.Hit(new Rect2(minusR - minus - 6, ry - 4, minus + 14, PhonePainter.RowH + 8), Minus + i);
                    p.Text(tx, ry, row == SettingsRow.Music ? Loc.T("muzyka") : Loc.T("dzwieki"), ink, TextAlign.Left, minusR - minus - 6 - tx);
                    break;
                }
                case SettingsRow.Link:
                    p.Icon(Assets.TouchIcons, Touch.TouchIcon.Link, Assets.Icon, new Vector2(tx - 2, ry + (PhonePainter.RowH - 16) / 2));
                    p.Text(tx + 18, ry, "planbudowlany.online", Ink.Brand);
                    p.Text(right, ry, ">", Ink.Dim, TextAlign.Right);
                    break;
                default:
                {
                    var (label, value, kind) = Describe(row);
                    var pw = value.Length > 0 ? p.Pill(right, ry, value, kind) : p.Text(right, ry, ">", Ink.Dim, TextAlign.Right);
                    var labelInk = row == SettingsRow.Abandon ? Ink.Late : ink;
                    p.Text(tx, ry, label, labelInk, TextAlign.Left, right - pw - 6 - tx);
                    break;
                }
            }
            p.HitRow(card, k, i);
        }
        return card.End.Y;
    }

    private (string Label, string Value, PillKind Kind) Describe(SettingsRow row) => row switch
    {
        SettingsRow.Vibration => (Loc.T("wibracje"), GameSettings.Vibration ? Loc.T("wl_4") : Loc.T("wyl"), GameSettings.Vibration ? PillKind.Done : PillKind.Gray),
        SettingsRow.Controls => (Loc.T("sterowanie"), GameSettings.Controls == ControlScheme.Swipe ? Loc.T("gesty_pasek") : Loc.T("galka_pasek"), PillKind.Group),
        SettingsRow.Hand => (Loc.T("pasek_akcji"), GameSettings.LeftHanded ? Loc.T("lewa_reka") : Loc.T("prawa_reka"), PillKind.Group),
        SettingsRow.Text => (Loc.T("tekst"), GameSettings.LargeText ? Loc.T("duzy") : Loc.T("normalny"), GameSettings.LargeText ? PillKind.Brand : PillKind.Group),
        SettingsRow.Filter => (_d.FilterText("title"), _d.ScreenFilters[ScreenFilter.Resolve(_d, _p)].Short,
            ScreenFilter.Resolve(_d, _p) > 0 ? PillKind.Done : PillKind.Gray),
        SettingsRow.Language => (Loc.T("jezyk_language"), Loc.English ? "English" : "Polski", PillKind.Group),
        SettingsRow.View => (Loc.T("widok_mapy"), GameSettings.ThreeQuarter ? Loc.T("widok_3_4") : Loc.T("widok_plaski"), GameSettings.ThreeQuarter ? PillKind.Brand : PillKind.Group),
        SettingsRow.Lights => (Loc.T("efekty_swietlne"), GameSettings.Lights ? Loc.T("wl_4") : Loc.T("wyl"), GameSettings.Lights ? PillKind.Done : PillKind.Gray),
        SettingsRow.Font => (Loc.T("czcionka"), PixelFont.Face != FontFace.Pixel ? Loc.T("czcionka_czytelna") : Loc.T("czcionka_pikselowa"), PillKind.Group),
        SettingsRow.Help => (Loc.T("jak_grac"), "", PillKind.Gray),
        SettingsRow.SaveExit => (Loc.T("zapisz_i_wyjdz"), "", PillKind.Gray),
        SettingsRow.Abandon => (_confirm ? Loc.T("na_pewno_porzucic_jeszcze_raz") : Loc.T("porzuc_budowe"), _confirm ? Loc.T("tak") : "", PillKind.Late),
        _ => ("", "", PillKind.Gray),
    };
}
