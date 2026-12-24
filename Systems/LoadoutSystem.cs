using System;

namespace Quartermaster.Systems;

public static partial class LoadoutSystem
{
  public class Loadout
  {
    public readonly string Name;
    public readonly int MeleeWeapon;
    public readonly int Sidearm;
    public readonly int MainWeapon;
    public readonly int SecondaryWeapon;
    public readonly int Grenade;

    public Loadout(string name, int melee, int sidearm, int main, int secondary, int grenade)
    {
      Name = name;
      MeleeWeapon = melee;
      Sidearm = sidearm;
      MainWeapon = main;
      SecondaryWeapon = secondary;
      Grenade = grenade;
    }

    public Loadout(string name, MeleeWeapon melee, Sidearm sidearm, MainWeapon main, SecondaryWeapon secondary, Grenade grenade)
    : this(name, (int)melee, (int)sidearm, (int)main, (int)secondary, (int)grenade) { }

    public void Apply()
    {
      var wm = WeaponManager.Instance;
      wm.AllWeaponsUnEquip();

      wm.MeleeWeapon = MeleeWeapon;
      wm.Sidearm = Sidearm;
      wm.MainWeapon = MainWeapon;
      wm.SecondaryWeapon = SecondaryWeapon;
      wm.HandGrenade = Grenade;

      wm.WeightRecalculation();

      var wUI = WeaponsUI.Instance;

      //This is how the base game does it
      //instead of calling UpdateAll so there may be side effects
      wUI.UpdateMelee();
      wUI.UpdateSidearm();
      wUI.UpdateMainWeap();
      wUI.UpdateSecWeap();
      wUI.UpdateHandGrenade();
    }
  }

  internal static void PlayerResAtHospital()
  {
    LogInfo("Player has died");

    if (GameManager.Instance.InUSA)
    {
      LogInfo("Skipping this run, we're in the US");
      return;
    }

    Loadout next;
    //US Loadout
    if (GameManager.Instance.Faction == 1)
      next = RandomUSLoadout();
    //VC loadout
    else
      next = RandomVCLoadout();

    QuickTextUI.Instance.SetText($"Kit: {next.Name}");
    next.Apply();
  }
}
