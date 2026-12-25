namespace Quartermaster.Systems.Loadouts;

public static partial class LoadoutSystem
{
  internal static void PlayerResAtHospital()
  {
    if (GameManager.Instance.InUSA || GameManager.Instance.InHawaii)
      return;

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
