using HarmonyLib;
using UnityEngine;

namespace Quartermaster.Patches;

internal static class SunFlareTweak
{
  [HarmonyPatch(typeof(PlayerMotor), nameof(PlayerMotor.Awake)), HarmonyPostfix]
  internal static void Begone()
  {
    var sun = GameObject.Find("SunFlareParent/SunFlareRotator/SunFlare");
    Object.Destroy(sun.GetComponent<Light>());
    LogInfo("I have killed the sun");
  }
}
