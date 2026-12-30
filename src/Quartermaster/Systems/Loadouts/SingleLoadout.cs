namespace Quartermaster.Systems.Loadouts;

public class SingleLoadout : Loadout
{
  public override string Name => LoadoutName;
  private readonly string LoadoutName;
  private readonly int MeleeWeapon;
  private readonly int Sidearm;
  private readonly int MainWeapon;
  private readonly int SecondaryWeapon;
  private readonly int Grenade;

  public SingleLoadout(string name, int melee, int sidearm, int main, int secondary, int grenade)
  {
    LoadoutName = name;
    MeleeWeapon = melee;
    Sidearm = sidearm;
    MainWeapon = main;
    SecondaryWeapon = secondary;
    Grenade = grenade;
  }

  public SingleLoadout(string name, MeleeWeapon melee, Sidearm sidearm, MainWeapon main, SecondaryWeapon secondary, Grenade grenade)
  : this(name, (int)melee, (int)sidearm, (int)main, (int)secondary, (int)grenade) { }

  protected override void SetValues(WeaponManager wm)
  {
    wm.MeleeWeapon = MeleeWeapon;
    wm.Sidearm = Sidearm;
    wm.MainWeapon = MainWeapon;
    wm.SecondaryWeapon = SecondaryWeapon;
    wm.HandGrenade = Grenade;
  }
}
