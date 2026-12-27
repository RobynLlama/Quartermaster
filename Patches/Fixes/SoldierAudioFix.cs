using HarmonyLib;
using UnityEngine;

namespace Quartermaster.Patches;

internal static class SoldierAudioFix
{
  [HarmonyPatch(typeof(SoldierAI), nameof(SoldierAI.AudioSourcesSetup)), HarmonyPrefix]
  internal static bool SetupAudioSources(SoldierAI __instance)
  {
    var soldier = __instance.FromSoldierMotor;
    var newSource = __instance.gameObject.AddComponent<AudioSource>();
    soldier.AudioSourcesWeap.Add(newSource);

    newSource.volume = soldier.MusketAudioSource.volume;
    newSource.pitch = soldier.MusketAudioSource.pitch;
    newSource.playOnAwake = false;
    newSource.priority = soldier.MusketAudioSource.priority;
    newSource.spatialBlend = 1f;
    newSource.dopplerLevel = 0f;
    newSource.rolloffMode = soldier.MusketAudioSource.rolloffMode;
    AnimationCurve customCurve = soldier.MusketAudioSource.GetCustomCurve(AudioSourceCurveType.CustomRolloff);
    newSource.SetCustomCurve(AudioSourceCurveType.CustomRolloff, customCurve);
    newSource.maxDistance = soldier.MusketAudioSource.maxDistance;

    return false;
  }
}
