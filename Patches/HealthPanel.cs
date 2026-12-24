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
    textItem.rectTransform.sizeDelta = new(450, 30);
    textItem.rectTransform.pivot = new(0f, 0.5f);
    textItem.transform.localPosition = new(-280f, -10f, 0f);
    textItem.text = "Vitality: ";
    textItem.color = new(1f, 0.66f, 0.68f, 1f);
    VitalitySystem.VitalityTextArea = textItem;
    VitalitySystem.ClampVitality();
  }
}
