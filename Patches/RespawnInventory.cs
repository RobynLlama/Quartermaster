using HarmonyLib;

namespace Quartermaster.Patches;

internal static class RespawningInventoryPatches
{
  internal class InventoryStateInfo
  {
    public readonly int JankyBars = RationsManager.Instance.JankyBars;
    public readonly int Rations = PlayerMotor.Instance.Rations;

    public void ApplyStateToInventory()
    {
      RationsManager.Instance.JankyBars = JankyBars;
      if (Rations > 0)
        PlayerMotor.Instance.Rations = Rations;
      else
        PlayerMotor.Instance.Rations = 1;

      RationSubMenuUI.Instance.UpdateRationsSubMenu();
    }
  }

  #region Janky Bar

  [HarmonyPatch(typeof(WeaponManager), nameof(WeaponManager.RefillAllAmmoOnRespawn)), HarmonyPrefix]
  internal static void RespawnPrefix(ref InventoryStateInfo __state)
  {
    __state = new();
  }

  [HarmonyPatch(typeof(WeaponManager), nameof(WeaponManager.RefillAllAmmoOnRespawn)), HarmonyPostfix]
  internal static void RespawnPostfix(ref InventoryStateInfo __state)
  {
    __state.ApplyStateToInventory();
  }

  #endregion
}
