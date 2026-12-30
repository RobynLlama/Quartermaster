namespace Quartermaster.Systems.Loadouts;

public abstract class Loadout
{
  public abstract string Name { get; protected set; }
  public void Apply()
  {
    var wm = WeaponManager.Instance;
    wm.AllWeaponsUnEquip();

    SetValues(wm);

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
  protected abstract void SetValues(WeaponManager wm);
}
