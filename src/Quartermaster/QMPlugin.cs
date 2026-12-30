using System.Linq;
using System.Text;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Quartermaster.Patches;
using Quartermaster.Systems;
using Quartermaster.Systems.Saving;

namespace Quartermaster;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class QuartermasterPlugin : BasePlugin
{
  //Not sure if we have analyzers for this yet but these are forgiven
  //because Load() is the constructor and we have bigger problems if
  //they are null
  internal static ManualLogSource Logger = null!;
  internal static QuartermasterConfig QMConfig = null!;
  public override void Load()
  {
    Logger = Log;
    Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    QMConfig = new(Config);

    Harmony patcher = new(MyPluginInfo.PLUGIN_GUID);
    StringBuilder sb = new("Applied the following items:\n");

    if (QMConfig.EnableFixes.Value)
    {
      sb.AppendLine("  Rations Submenu Fix");
      sb.AppendLine("  Soldier Audio Fix");
      sb.AppendLine("  Villager Fix");
      sb.AppendLine("  Weapons UI Text Fix");
      patcher.PatchAll(typeof(RationsSubMenuFix));
      patcher.PatchAll(typeof(SoldierAudioFix));
      patcher.PatchAll(typeof(VillagerFix));
      patcher.PatchAll(typeof(WeaponsUITextFix));
    }

    if (QMConfig.EnableAirForceTweak.Value)
    {
      sb.AppendLine("  AI FireSupport Tweak & Radio warnings");
      patcher.PatchAll(typeof(AIFireSupportTweak));
    }

    if (QMConfig.EnableInventoryTweak.Value)
    {
      sb.AppendLine("  Respawning Inventory Tweak");
      patcher.PatchAll(typeof(RespawningInventoryTweak));
      SaveSystem.AddSavedData<InventorySaveData>();
    }

    if (QMConfig.EnableSunTweak.Value)
    {
      sb.AppendLine("  Sun Flare Tweak");
      patcher.PatchAll(typeof(SunFlareTweak));
    }

    if (QMConfig.EnableFlashlightTweak.Value)
    {
      sb.AppendLine("  US Flashlight Tweak");
      patcher.PatchAll(typeof(FlashlightTweak));
    }

    if (QMConfig.EnableCantinaSystem.Value)
    {
      sb.AppendLine("  Cantina System Overhaul");
      patcher.PatchAll(typeof(CantinaSystemPatches));
      CantinaSystem.ResetSystem();
      SaveSystem.AddSavedData<CantinaSystemSaveData>();
    }

    if (QMConfig.EnableVitalitySystem.Value)
    {
      sb.AppendLine("  Vitality System Overhaul");
      patcher.PatchAll(typeof(VitalitySystemPatches));
      VitalitySystem.ResetSystem();
      SaveSystem.AddSavedData<VitalitySystemSaveData>();
    }

    if (QMConfig.EnableLoadoutSystem.Value)
    {
      sb.AppendLine("  Loadout System Overhaul");
      patcher.PatchAll(typeof(LoadoutSystemPatches));
    }

    if (QMConfig.EnableSaveSystem.Value)
    {
      sb.AppendLine("  Save System Overhaul");
      patcher.PatchAll(typeof(SaveSystemPatches));
    }
    else
    {
      sb.AppendLine("  Basic Reset Patch (No Save System)");
      patcher.PatchAll(typeof(NoSaveSystemPatches));
    }

    sb.AppendLine($"\nApplied {patcher.GetPatchedMethods().Count()} patches");
    LogInfo(sb.ToString());

    /*
    //Debugging which patches I messed up
    StringBuilder sb = new("Patched Methods:\n");
    foreach (var item in patcher.GetPatchedMethods())
    {
      sb.AppendLine("  " + item.Name);
    }
    Log.LogInfo(sb.ToString());
    */
  }
}
