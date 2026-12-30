using Quartermaster.Utils;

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
      next = USLoadouts.PickOne();
    //VC loadout
    else
      next = VCLoadouts.PickOne();

    QuickTextUI.Instance.SetText($"Kit: {next.Name}");
    next.Apply();
  }
}
