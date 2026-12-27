using HarmonyLib;
using TerraFX.Interop.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Quartermaster.Patches;

internal static class WeaponsUITextFix
{
  [HarmonyPatch(typeof(WeaponsUI), nameof(WeaponsUI.Start)), HarmonyPostfix]
  internal static void FixWeaponsUITextMismatches()
  {

    LogInfo("Doing weapon thing");

    if (WeaponsUI.Instance == null)
    {
      LogErr("WeaponsUI is dead");
      return;
    }

    if (WeaponsUI.Instance.MainWeaponUI == null)
    {
      LogErr("WeaponsUI.MainWeaponUI is dead");
      return;
    }

    for (int i = 0; i < WeaponsUI.Instance.MainWeaponUI.Count; i++)
    {
      //skip the unarmed item, could probably start at i=1 tbh
      if (WeaponsUI.Instance.MainWeaponUI[i] == null)
        continue;

      var weapName = WeaponManager.Instance.MainWeaponNames[i];
      var mainText = WeaponsUI.Instance.MainWeapAmmoMagazines[i];

      if (mainText == null)
        continue;

      //The code is so spaghetti there are multiple top level names
      //and multiple second order names mixed and matched

      static Transform DescendFirstStep(Transform parent, bool descendAllowed = false)
      {
        if (parent.Find("MGTextUI") is Transform child)
          return child;
        if (parent.Find("Texts") is Transform otherChild)
          return otherChild;

        if (descendAllowed)
        {
          //Some UIs are buried in one layer of another object
          //Mostly the Mosin, I think
          for (int i = 0; i < parent.childCount; i++)
          {
            if (DescendFirstStep(parent.GetChild(i), false) is Transform subFolder)
              return subFolder;
          }
        }

        return null;
      }

      static Transform DescendSecondStep(Transform parent)
      {
        if (parent.Find("MagazinesLeftText") is Transform child)
          return child;
        if (parent.Find("MagsLeftText") is Transform child2)
          return child2;
        if (parent.Find("FuelLeftText") is Transform flamerChild)
          return flamerChild;

        return null;
      }

      Transform firstParent = WeaponsUI.Instance.MainWeaponUI[i].transform;
      Transform mainUIItem = null;

      if (DescendFirstStep(firstParent, true) is Transform firstChild)
        if (DescendSecondStep(firstChild) is Transform secondChild)
          mainUIItem = secondChild;

      if (mainUIItem == null)
      {
        LogWarn($"WeaponsUI Fixer Patch skipping {weapName}, {i}");
        continue;
      }

      var mainUIText = mainUIItem.GetComponent<Text>();

      if (mainUIText is null)
      {
        LogWarn($"Skipping {weapName}, unable to get text from {mainUIItem.name}");
        continue;
      }

      if (mainUIText.GetInstanceID() != mainText.GetInstanceID())
      {
        LogInfo($"Weapon {weapName} has invalid magazine text, fixing");
        WeaponsUI.Instance.MainWeapAmmoMagazines[i] = mainUIText;
      }
    }
  }
}
