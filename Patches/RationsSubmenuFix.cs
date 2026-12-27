using HarmonyLib;
using Quartermaster.Systems;

namespace Quartermaster.Patches;

internal static class RationsSubMenuFix
{
  [HarmonyPatch(typeof(RationSubMenuUI), nameof(RationSubMenuUI.UpdateRationsSubMenu)), HarmonyPostfix]
  internal static void FixRationsMenuDisplay()
  {
    //It seems like Dex was, at one time, part of the ration
    //menu and is writing its value to the Janky Bar display
    //leaving it permanently displaying as 2 bars
    RationSubMenuUI.Instance.SubMenuItemCountTexts[6].text =
      RationsManager.Instance.JankyBars.ToString();

    //Cooked meat updates everything except the amount when it is 0
    //the display breaks if you cook meat then eat it
    if (RationsManager.Instance.MeatCooked.Count == 0)
    {
      RationSubMenuUI.Instance.SubMenuTexts[2].text = "None";
      RationSubMenuUI.Instance.SubMenuItemCountTexts[2].text = "0";
    }

    //Rations menu raw meat only updates if its >0 which breaks
    //the display if you get raw meat then use it
    if (RationsManager.Instance.MeatRaw.Count == 0)
    {
      RationSubMenuUI.Instance.SubMenuTexts[3].text = "None";
      RationSubMenuUI.Instance.SubMenuItemCountTexts[3].text = "0";
    }

    CantinaSystem.UpdateRationsSubMenu();
  }
}
