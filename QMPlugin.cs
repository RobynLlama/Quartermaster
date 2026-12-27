using System.Linq;
using System.Text;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Quartermaster.Patches;
using Quartermaster.Systems;

namespace Quartermaster;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class QuartermasterPlugin : BasePlugin
{
  internal static ManualLogSource Logger;
  public override void Load()
  {
    Logger = Log;
    Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

    Harmony patcher = new(MyPluginInfo.PLUGIN_GUID);

    patcher.PatchAll(typeof(PlayerDefeatPatches));
    patcher.PatchAll(typeof(PlayerConsumptionPatches));
    patcher.PatchAll(typeof(RespawningInventoryPatches));
    patcher.PatchAll(typeof(RationsSubMenuFix));
    patcher.PatchAll(typeof(HealthPanelPatches));
    patcher.PatchAll(typeof(SaveLoadPatches));
    patcher.PatchAll(typeof(FlashlightPatches));
    patcher.PatchAll(typeof(SunFlareFix));
    patcher.PatchAll(typeof(SoldierAudioFix));
    patcher.PatchAll(typeof(VillagerFix));
    patcher.PatchAll(typeof(FireSupportReduction));
    patcher.PatchAll(typeof(PlayerMotorPatches));
    patcher.PatchAll(typeof(JerrycanWaterSupplyPatches));
    patcher.PatchAll(typeof(WeaponsUITextFix));

    Log.LogInfo($"Applied {patcher.GetPatchedMethods().Count()} patches");
    VitalitySystem.ChangeSlot();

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
