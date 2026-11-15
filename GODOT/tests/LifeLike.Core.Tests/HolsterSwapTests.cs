namespace LifeLike.Core.Tests;

/// <summary>
/// v0.23.2 (UI 3): kabura a plecak – BackpackHolster (zamiana broni plecak ↔ kabura) i Unequip(UnequipHolster)
/// (do plecaka albo do PSZOK-u): ulepszenia broni (poziom, cecha, ładunki, oczekujący wybór), rzadkość i profity
/// zostają przy broni; tura na placu, bez tury w Hurtowni; pusta kabura, brak pasa, pełny plecak.
/// </summary>
public class HolsterSwapTests
{
    private static GameData D => TestData.D;

    private static int Wi(string id) => Array.FindIndex(D.Weapons, w => w.Id == id);

    /// <summary>Extra jak Game.PackWeaponExtra: poziom, cecha + 1, ładunki, oczekujący wybór cechy.</summary>
    private static int Extra(int lvl, int trait, int charges, bool pending) =>
        (lvl & 15) | (((trait + 1) & 15) << 4) | ((charges & 15) << 8) | (pending ? 1 << 12 : 0);

    private static Game WithBelt()
    {
        var g = TestData.Arena(0);
        g.Equip(D.BeltSlot, Game.BeltTier, 0);
        Assert.True(g.HasBelt());
        return g;
    }

    private static void Holster(Game g, string id, int rarity, int perks, int lvl, int trait, int charges, bool pending)
    {
        g.Weapon2 = Wi(id);
        g.Weapon2Rarity = (byte)rarity;
        g.Weapon2Perks = (byte)perks;
        g.Weapon2Lvl = (sbyte)lvl;
        g.Weapon2Trait = (sbyte)trait;
        g.Weapon2Charges = (sbyte)charges;
        g.Weapon2TraitPending = pending;
    }

    private static void Hurtownia(Game g)
    {
        g.St = GameStatus.StageClear;
        g.ActCleared = true;
    }

    [Fact]
    public void ToolsUsedHereExist()
    {
        Assert.True(Wi("lom") >= 0 && Wi("siekiera") >= 0);
        Assert.True(D.BeltSlot >= 0);
    }

    [Fact]
    public void BackpackHolsterSwapsKeepingUpgradesAndCostsTurnOnSite()
    {
        var g = WithBelt();
        Holster(g, "lom", 1, 3, 2, 0, 3, false);
        g.Backpack[1] = BackpackItem.Weapon(Wi("siekiera"), 2, 5, Extra(3, 1, 2, true));
        var turns = g.Turns;
        Assert.True(g.BackpackHolster(1));
        Assert.Equal(turns + 1, g.Turns);
        Assert.Equal(Wi("siekiera"), g.Weapon2);
        Assert.Equal(2, g.Weapon2Rarity);
        Assert.Equal(5, g.Weapon2Perks);
        Assert.Equal(3, g.Weapon2Lvl);
        Assert.Equal(1, g.Weapon2Trait);
        Assert.Equal(2, g.Weapon2Charges);
        Assert.True(g.Weapon2TraitPending);
        var old = g.Backpack[1]; // poprzednia broń z kabury w tym samym miejscu plecaka
        Assert.Equal(BackpackKind.Weapon, old.Kind);
        Assert.Equal(Wi("lom"), old.Id);
        Assert.Equal(1, old.Rarity);
        Assert.Equal(3, old.Perks);
        Assert.Equal(Extra(2, 0, 3, false), old.Extra);
        Assert.Equal(1, g.BackpackCount());
        Assert.True(g.WeaponOverride < 0); // broń w ręku bez zmian
    }

    [Fact]
    public void BackpackHolsterRoundTripRestoresWeapon()
    {
        var g = WithBelt();
        Holster(g, "lom", 2, 1, 4, 2, 1, true);
        g.Backpack[0] = BackpackItem.Weapon(Wi("siekiera"), 0, 0, 0);
        Assert.True(g.BackpackHolster(0));
        Assert.True(g.BackpackHolster(0));
        Assert.Equal(Wi("lom"), g.Weapon2);
        Assert.Equal(2, g.Weapon2Rarity);
        Assert.Equal(1, g.Weapon2Perks);
        Assert.Equal(4, g.Weapon2Lvl);
        Assert.Equal(2, g.Weapon2Trait);
        Assert.Equal(1, g.Weapon2Charges);
        Assert.True(g.Weapon2TraitPending);
        Assert.Equal(Wi("siekiera"), g.Backpack[0].Id);
        Assert.Equal(Extra(0, -1, 0, false), g.Backpack[0].Extra);
    }

    [Fact]
    public void BackpackHolsterIntoEmptyHolsterFreesSlot()
    {
        var g = WithBelt();
        Assert.Equal(-1, g.Weapon2);
        g.Backpack[2] = BackpackItem.Weapon(Wi("lom"), 1, 0, Extra(1, -1, 0, false));
        Assert.True(g.BackpackHolster(2));
        Assert.Equal(Wi("lom"), g.Weapon2);
        Assert.Equal(1, g.Weapon2Lvl);
        Assert.Equal(-1, g.Weapon2Trait);
        Assert.True(g.Backpack[2].Empty);
        Assert.Equal(0, g.BackpackCount());
    }

    [Fact]
    public void BackpackHolsterNeedsBeltWeaponAndUsableBackpack()
    {
        var g = TestData.Arena(0); // bez pasa z kaburą
        g.Backpack[0] = BackpackItem.Weapon(Wi("lom"), 1, 0, 0);
        var turns = g.Turns;
        Assert.False(g.HasBelt());
        Assert.False(g.BackpackHolster(0));
        Assert.Equal(Wi("lom"), g.Backpack[0].Id);
        Assert.Equal(-1, g.Weapon2);
        Assert.Equal(turns, g.Turns);
        var h = WithBelt();
        h.Backpack[0] = BackpackItem.Gear(0, 1, 0);
        Assert.False(h.BackpackHolster(0)); // sprzęt nie trafia do kabury
        Assert.False(h.BackpackHolster(1)); // pusty slot
        Assert.False(h.BackpackHolster(-1));
        Assert.False(h.BackpackHolster(Game.MaxBackpack));
        h.Backpack[1] = BackpackItem.Weapon(Wi("lom"), 0, 0, 0);
        h.St = GameStatus.StageClear; // koniec etapu bez Hurtowni: plecak nieczynny
        h.ActCleared = false;
        Assert.False(h.BackpackHolster(1));
    }

    [Fact]
    public void BackpackHolsterInHurtowniaCostsNoTurn()
    {
        var g = WithBelt();
        Holster(g, "lom", 0, 0, 0, -1, 0, false);
        g.Backpack[0] = BackpackItem.Weapon(Wi("siekiera"), 1, 0, 0);
        Hurtownia(g);
        var turns = g.Turns;
        Assert.True(g.BackpackHolster(0));
        Assert.Equal(turns, g.Turns);
        Assert.Equal(Wi("siekiera"), g.Weapon2);
        Assert.Equal(Wi("lom"), g.Backpack[0].Id);
    }

    [Fact]
    public void UnequipHolsterToBackpackKeepsUpgrades()
    {
        var g = WithBelt();
        Holster(g, "lom", 2, 4, 3, 1, 2, true);
        var turns = g.Turns;
        Assert.True(g.CanUnequip(Game.UnequipHolster, false));
        Assert.True(g.Unequip(Game.UnequipHolster, false));
        Assert.Equal(turns + 1, g.Turns);
        Assert.Equal(-1, g.Weapon2);
        Assert.True(g.HasBelt()); // pas zostaje
        var it = g.Backpack[0];
        Assert.Equal(BackpackKind.Weapon, it.Kind);
        Assert.Equal(Wi("lom"), it.Id);
        Assert.Equal(2, it.Rarity);
        Assert.Equal(4, it.Perks);
        Assert.Equal(Extra(3, 1, 2, true), it.Extra);
        Assert.False(g.CanUnequip(Game.UnequipHolster, false)); // pusta kabura
        Assert.False(g.Unequip(Game.UnequipHolster, true));
        Assert.True(g.BackpackHolster(0)); // i z powrotem do kabury
        Assert.Equal(3, g.Weapon2Lvl);
        Assert.True(g.Weapon2TraitPending);
    }

    [Fact]
    public void UnequipHolsterInHurtowniaCostsNoTurn()
    {
        var g = WithBelt();
        Holster(g, "lom", 1, 0, 0, -1, 0, false);
        Hurtownia(g);
        var turns = g.Turns;
        Assert.True(g.Unequip(Game.UnequipHolster, false));
        Assert.Equal(turns, g.Turns);
        Assert.Equal(Wi("lom"), g.Backpack[0].Id);
    }

    [Fact]
    public void UnequipHolsterNeedsBeltAndRoom()
    {
        var g = TestData.Arena(0);
        g.Weapon2 = Wi("lom"); // broń bez pasa (stan niemożliwy w grze) – kabury nie ma
        Assert.False(g.CanUnequip(Game.UnequipHolster, false) || g.CanUnequip(Game.UnequipHolster, true));
        var h = WithBelt();
        Holster(h, "lom", 1, 0, 0, -1, 0, false);
        for (var k = 0; k < h.BackpackSlots(); k++) h.Backpack[k] = BackpackItem.Gear(0, 0, 0);
        var turns = h.Turns;
        Assert.False(h.CanUnequip(Game.UnequipHolster, false)); // pełny plecak
        Assert.False(h.Unequip(Game.UnequipHolster, false));
        Assert.Equal(Wi("lom"), h.Weapon2);
        Assert.Equal(turns, h.Turns);
        Assert.True(h.CanUnequip(Game.UnequipHolster, true)); // PSZOK nie potrzebuje miejsca
    }

    [Fact]
    public void RecycleFromHolsterGivesXpAndHp()
    {
        var g = WithBelt();
        Holster(g, "lom", 2, 0, 0, -1, 0, false);
        g.Hero.Hp = 5;
        var xp = g.RunXp;
        var turns = g.Turns;
        var expect = g.PszokXpFor(BackpackItem.Weapon(Wi("lom"), 2, 0, 0));
        Assert.True(g.Unequip(Game.UnequipHolster, true));
        Assert.Equal(-1, g.Weapon2);
        Assert.Equal(0, g.BackpackCount()); // nic nie trafia do plecaka
        Assert.True(g.RunXp >= xp + expect || g.HeroLevel > 1);
        Assert.Equal(Math.Min(g.Hero.MaxHp, 5 + D.PszokHp), g.Hero.Hp);
        Assert.Equal(turns + 1, g.Turns);
    }

    [Fact]
    public void ClassWeaponInHolsterGoesToBackpackButNotToPszok()
    {
        var g = WithBelt();
        g.Weapon2 = g.CDef.Weapon;
        Assert.False(g.CanUnequip(Game.UnequipHolster, true));
        Assert.False(g.Unequip(Game.UnequipHolster, true));
        Assert.Equal(g.CDef.Weapon, g.Weapon2);
        Assert.True(g.Unequip(Game.UnequipHolster, false));
        Assert.Equal(g.CDef.Weapon, g.Backpack[0].Id);
    }
}
