using HarmonyLib;
using Quartermaster.Systems;
using UnityEngine;
using UnityEngine.UI;

namespace Quartermaster.Patches;

internal static class HealthPanelPatches
{
  [HarmonyPatch(typeof(HealthUI), nameof(HealthUI.Awake)), HarmonyPostfix]
  internal static void VitalityPanelAddon()
  {
    var parent = HealthUI.Instance.gameObject.transform.Find("HealthMainUI").gameObject;
    var textPref = parent.transform.Find("WaterSlider/TextLeft").gameObject;
    var vitalityPanel = new GameObject("Vitality Panel");
    vitalityPanel.transform.SetParent(parent.transform, false);
    vitalityPanel.transform.localPosition = new(0, 160, 0);
    var textInst = Object.Instantiate(textPref, vitalityPanel.transform);
    var textItem = textInst.GetComponent<Text>();
    textItem.resizeTextForBestFit = true;
    textItem.text = "Vitality: ";
    textItem.color = new(1f, 0.66f, 0.68f, 1f);
    VitalitySystem.VitalityTextArea = textItem;
    VitalitySystem.ClampVitality();
  }
}
