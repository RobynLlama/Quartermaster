using System;
using System.Collections.Generic;
using System.Linq;

namespace Quartermaster.Systems.Loadouts;

public class RandomizedLoadout : Loadout
{
  private readonly int[] MeleeWeapons;
  private readonly int[] Sidearms;
  private readonly int[] MainWeapons;
  private readonly int[] SecondaryWeapons;
  private readonly int[] Grenades;

  public RandomizedLoadout(string name, IEnumerable<int> melee, IEnumerable<int> sidearm, IEnumerable<int> main, IEnumerable<int> second, IEnumerable<int> grenade)
  {
    Name = name;
    MeleeWeapons = [.. melee];
    Sidearms = [.. sidearm];
    MainWeapons = [.. main];
    SecondaryWeapons = [.. second];
    Grenades = [.. grenade];
  }

  public RandomizedLoadout(string name, IEnumerable<MeleeWeapon> melee, IEnumerable<Sidearm> sidearm, IEnumerable<MainWeapon> main, IEnumerable<SecondaryWeapon> second, IEnumerable<Grenade> grenade)
  {
    Name = name;
    MeleeWeapons = [.. melee.Select(x => (int)x)];
    Sidearms = [.. sidearm.Select(x => (int)x)];
    MainWeapons = [.. main.Select(x => (int)x)];
    SecondaryWeapons = [.. second.Select(x => (int)x)];
    Grenades = [.. grenade.Select(x => (int)x)];
  }

  private static int GetRandomFromArray(int[] list)
    => list[Random.Shared.Next(list.Length)];
  protected override void SetValues(WeaponManager wm)
  {
    wm.MeleeWeapon = GetRandomFromArray(MeleeWeapons);
    wm.Sidearm = GetRandomFromArray(Sidearms);
    wm.MainWeapon = GetRandomFromArray(MainWeapons);
    wm.SecondaryWeapon = GetRandomFromArray(SecondaryWeapons);
    wm.HandGrenade = GetRandomFromArray(Grenades);
  }
}
