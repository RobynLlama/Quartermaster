using HarmonyLib;

namespace Quartermaster.Patches;

internal static class RationsSubMenuFix
{
  [HarmonyPatch(typeof(RationSubMenuUI), nameof(RationSubMenuUI.UpdateRationsSubMenu)), HarmonyPostfix]
  internal static void FixJankyBarDisplay()
  {
    //It seems like Dex was, at one time, part of the ration
    //menu and is writing its value to the Janky Bar display
    RationSubMenuUI.Instance.SubMenuItemCountTexts[6].text =
      RationsManager.Instance.JankyBars.ToString();
  }
}
