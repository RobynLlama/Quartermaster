using HarmonyLib;

namespace Quartermaster.Patches;

internal static class RespawningInventoryPatches
{
  internal class InventoryStateInfo()
  {
    public readonly int JankyBars = RationsManager.Instance.JankyBars;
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
    RationsManager.Instance.JankyBars = __state.JankyBars;
    RationSubMenuUI.Instance.UpdateRationsSubMenu();
    //LogInfo($"Keeping player Janky Bars at {__state.JankyBars}");
  }

  #endregion
}
