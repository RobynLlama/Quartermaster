using HarmonyLib;
using UnityEngine;

namespace Quartermaster.Patches;

internal static class SunFlareFix
{
  [HarmonyPatch(typeof(PlayerMotor), nameof(PlayerMotor.Awake)), HarmonyPostfix]
  internal static void Begone()
  {
    Object.Destroy(GameObject.Find("SunFlareParent"));
    LogInfo("I have killed the sun");
  }
}
