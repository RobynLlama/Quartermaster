using System.Collections.Generic;
using Quartermaster.Utils;
using static Quartermaster.Utils.Utilities;

namespace Quartermaster.Systems.Loadouts;

public class RandomizedLoadout : Loadout
{
  public override string Name => LoadoutName;
  private readonly string LoadoutName;
  private readonly WeightedItem<MeleeWeapon>[] MeleeWeapons;
  private readonly WeightedItem<Sidearm>[] Sidearms;
  private readonly WeightedItem<MainWeapon>[] MainWeapons;
  private readonly WeightedItem<SecondaryWeapon>[] SecondaryWeapons;
  private readonly WeightedItem<Grenade>[] Grenades;

  public RandomizedLoadout(string name,
  IEnumerable<WeightedItem<MeleeWeapon>> melee,
  IEnumerable<WeightedItem<Sidearm>> sidearm,
  IEnumerable<WeightedItem<MainWeapon>> main,
  IEnumerable<WeightedItem<SecondaryWeapon>> second,
  IEnumerable<WeightedItem<Grenade>> grenade)
  {
    LoadoutName = name;
    MeleeWeapons = [.. melee];
    Sidearms = [.. sidearm];
    MainWeapons = [.. main];
    SecondaryWeapons = [.. second];
    Grenades = [.. grenade];
  }

  protected override void SetValues(WeaponManager wm)
  {
    wm.MeleeWeapon = (int)MeleeWeapons.PickOne();
    wm.Sidearm = (int)Sidearms.PickOne();
    wm.MainWeapon = (int)MainWeapons.PickOne();
    wm.SecondaryWeapon = (int)SecondaryWeapons.PickOne();
    wm.HandGrenade = (int)Grenades.PickOne();
  }
}
