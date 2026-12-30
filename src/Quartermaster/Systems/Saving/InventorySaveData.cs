using System.Text.Json.Serialization;

namespace Quartermaster.Systems.Saving;

/// <summary>
/// A save data to store the essentials such as food, water and candy
/// </summary>
[QuartermasterSaveData("Quartermaster.Inventory")]
public class InventorySaveData() : SavedData
{
  [JsonInclude]
  public float CantinaWaterPCT { get; set; } = 100f;
  [JsonInclude]
  public int JankyBarCount { get; set; } = 1;
  [JsonInclude]
  public int[] FoodGathered { get; set; } = [];
  [JsonInclude]
  public int[] MeatRaw { get; set; } = [];
  [JsonInclude]
  public int[] MeatCooked { get; set; } = [];

  public override void OnLoading()
  {
    var man = RationsManager.Instance;
    man.CantinaWaterPct = CantinaWaterPCT;
    man.JankyBars = JankyBarCount;
    CopyManagedToNativeList(man.FoodGathered, FoodGathered);
    CopyManagedToNativeList(man.MeatRaw, MeatRaw);
    CopyManagedToNativeList(man.MeatCooked, MeatCooked);
  }

  public override void OnSaving()
  {
    var man = RationsManager.Instance;
    CantinaWaterPCT = man.CantinaWaterPct;
    JankyBarCount = man.JankyBars;
    FoodGathered = [.. man.FoodGathered];
    MeatRaw = [.. man.MeatRaw];
    MeatCooked = [.. man.MeatCooked];
  }
}
