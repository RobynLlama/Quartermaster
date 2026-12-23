using System;

namespace Quartermaster.Systems;

public static partial class LoadoutSystem
{
  internal static void PlayerResAtHospital()
  {
    LogInfo("Player has died");

    if (GameManager.Instance.InUSA)
    {
      LogInfo("Skipping this run, we're in the US");
      return;
    }

    //Todo: Whitelist items per faction

    var wm = WeaponManager.Instance;

    QuickTextUI.Instance.SetText("You lost your weapons!");
    wm.AllWeaponsUnEquip();
    //US Loadout
    if (GameManager.Instance.Faction == 1)
    {
      //LogInfo("Using US loadout");
      //KaBar knife
      wm.MeleeWeapon = 2;
      //1911
      wm.Sidearm = 1;
      //M16A1
      wm.MainWeapon = 1;
      //Grenade Launcher
      wm.SecondaryWeapon = 1;
      //Standard Grenades
      wm.HandGrenade = 1;
    }
    //VC loadout
    else
    {
      //LogInfo("Using VC loadout");
      //KaBar knife
      wm.MeleeWeapon = 2;
      //Nagant Revolver
      wm.Sidearm = 21;
      //AK-47
      wm.MainWeapon = 20;
      //RPG-2
      wm.SecondaryWeapon = 23;
      //Stick Grenades
      wm.HandGrenade = 20;
    }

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
