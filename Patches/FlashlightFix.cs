using HarmonyLib;
using UnityEngine;

namespace Quartermaster.Patches;

internal static class FlashlightPatches
{
  [HarmonyPatch(typeof(WeaponManager), nameof(WeaponManager.Awake)), HarmonyPostfix]
  internal static void FixFlashLight()
  {
    var flash = WeaponManager.Instance.FlashLight.transform.Find("MX991Flashlight/Spot Light");
    var light = flash.GetComponent<Light>();
    light.color = new(1f, 0.6f, 0.22f, 1f);
    LogInfo("Changed flashlight for US soldiers");
  }
}
