using LifeLike.Core;
using System;
using Godot;

namespace LifeLike.Game.Settings;

/// <summary>
/// Ustawienia gry (klucz w rogu ekranu): głośność muzyki i dźwięków, wibracje, sterowanie dotykiem, ręka paska
/// akcji, wielkość tekstu, filtr ekranu (v0.21.53: siła, telefon, ograniczony ruch), język (v0.21.53 cz. 2), widok mapy
/// i efekty świetlne (v0.21.54), czcionka (v0.23.2). Zapis w user://settings.cfg (ConfigFile) - osobno od profilu gracza (profile.sav).
/// Test dymny i zrzuty nie czytają ani nie zapisują pliku (Persist = false).
/// </summary>
public static class GameSettings
{
    public const string Path = "user://settings.cfg";
    public const int VolumeSteps = 10;
    private const string Section = "settings";

    /// <summary>Muzyka i dźwięki: 0..VolumeSteps.</summary>
    public static int Music { get; set; } = 8;
    public static int Sound { get; set; } = VolumeSteps;
    public static bool Vibration { get; set; } = true;
    public static ControlScheme Controls { get; set; } = ControlScheme.Swipe;
    /// <summary>Pasek akcji dla lewej ręki (Atak po lewej, gałka po lewej).</summary>
    public static bool LeftHanded { get; set; }
    /// <summary>Duży tekst: większa skala całkowita interfejsu, gdy ekran na to pozwala.</summary>
    public static bool LargeText { get; set; }
    /// <summary>v0.21.53: filtr ekranu (id z GameData.ScreenFilters; zablokowany w profilu = klasyczny).</summary>
    public static string Filter { get; set; } = "klasyczny";
    /// <summary>Siła filtra: 1..FilterSteps (10 = pełny efekt).</summary>
    public static int FilterStrength { get; set; } = FilterSteps;
    /// <summary>Filtr także na telefonie, banerach i dymkach (wył. = tylko mapa, HUD i plansze).</summary>
    public static bool FilterPhone { get; set; } = true;
    /// <summary>Ograniczony ruch: bez falowania, drgnięć taśmy i animowanego ziarna / barwy.</summary>
    public static bool ReduceMotion { get; set; }
    /// <summary>v0.21.53 cz. 2 (#40): język gry ("pl" / "en"); domyślnie z języka systemu (polski - polski, inny - angielski).</summary>
    public static string Language { get; set; } = SystemLanguage();
    /// <summary>v0.21.54 (#63): widok mapy 3/4 (lekko z góry, wiersze 24 px) zamiast płaskiego; tylko rysowanie i trafianie w pola.</summary>
    public static bool ThreeQuarter { get; set; }
    /// <summary>v0.21.54 (#65): efekty świetlne – latarka czołowa, odblaski kałuż, błyski iskier i wybuchów (wył. = taniej na telefonie).</summary>
    public static bool Lights { get; set; } = true;
    /// <summary>
    /// v0.23.2 (UI 3): krój tekstu – "readable" (czytelny, wektorowy), "pixel" (pikselowy z GBA), "" = nie wybrano:
    /// czytelny na dotyku (telefon), pikselowy na komputerze. Stare settings.cfg bez klucza = "" (bez migracji).
    /// </summary>
    public static string Font { get; set; } = "";
    /// <summary>Czy rysować czytelną (wektorową) czcionką: wybór gracza albo domyślnie wg trybu dotyku.</summary>
    public static bool ReadableFont => Font.Length == 0 ? Gfx.Layout.Touch : Font == "readable";
    public const int FilterSteps = 10;
    public static bool Persist { get; set; }

    /// <summary>Po każdej zmianie (głośność muzyki, skala, pasek akcji).</summary>
    public static event Action Changed;

    public static float MusicVolume => Music / (float)VolumeSteps;
    public static float SoundVolume => Sound / (float)VolumeSteps;

    public static void Load()
    {
        Persist = true;
        var cfg = new ConfigFile();
        if (cfg.Load(Path) != Error.Ok) return;
        Music = Mathf.Clamp((int)cfg.GetValue(Section, "music", Music), 0, VolumeSteps);
        Sound = Mathf.Clamp((int)cfg.GetValue(Section, "sound", Sound), 0, VolumeSteps);
        Vibration = (bool)cfg.GetValue(Section, "vibration", Vibration);
        Controls = (int)cfg.GetValue(Section, "controls", (int)Controls) == 1 ? ControlScheme.Joystick : ControlScheme.Swipe;
        LeftHanded = (bool)cfg.GetValue(Section, "left_handed", LeftHanded);
        LargeText = (bool)cfg.GetValue(Section, "large_text", LargeText);
        Filter = (string)cfg.GetValue(Section, "filter", Filter);
        FilterStrength = Mathf.Clamp((int)cfg.GetValue(Section, "filter_strength", FilterStrength), 1, FilterSteps);
        FilterPhone = (bool)cfg.GetValue(Section, "filter_phone", FilterPhone);
        ReduceMotion = (bool)cfg.GetValue(Section, "reduce_motion", ReduceMotion);
        Language = (string)cfg.GetValue(Section, "language", Language) == "en" ? "en" : "pl";
        ThreeQuarter = (bool)cfg.GetValue(Section, "view_34", ThreeQuarter);
        Lights = (bool)cfg.GetValue(Section, "lights", Lights);
        Font = (string)cfg.GetValue(Section, "font", Font) is "readable" or "pixel" ? (string)cfg.GetValue(Section, "font", Font) : "";
    }

    /// <summary>Język systemu: "pl" dla polskiego, "en" dla każdego innego.</summary>
    public static string SystemLanguage() => OS.GetLocaleLanguage() == "pl" ? "pl" : "en";

    /// <summary>Zapis (gdy Persist) i powiadomienie obserwatorów.</summary>
    public static void Save()
    {
        if (Persist)
        {
            var cfg = new ConfigFile();
            cfg.SetValue(Section, "music", Music);
            cfg.SetValue(Section, "sound", Sound);
            cfg.SetValue(Section, "vibration", Vibration);
            cfg.SetValue(Section, "controls", (int)Controls);
            cfg.SetValue(Section, "left_handed", LeftHanded);
            cfg.SetValue(Section, "large_text", LargeText);
            cfg.SetValue(Section, "filter", Filter);
            cfg.SetValue(Section, "filter_strength", FilterStrength);
            cfg.SetValue(Section, "filter_phone", FilterPhone);
            cfg.SetValue(Section, "reduce_motion", ReduceMotion);
            cfg.SetValue(Section, "language", Language);
            cfg.SetValue(Section, "view_34", ThreeQuarter);
            cfg.SetValue(Section, "lights", Lights);
            cfg.SetValue(Section, "font", Font);
            cfg.Save(Path);
        }
        Changed?.Invoke();
    }
}
