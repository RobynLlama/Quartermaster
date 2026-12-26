using System.Linq;
using System.Text.Json.Serialization;
using Il2CppInterop.Runtime;

namespace Quartermaster.Systems.Saving;

public class RationsManagerDTO : SaveDTO
{
  [JsonInclude]
  public float CantinaWaterPCT { get; set; }
  [JsonInclude]
  public float HydrationPCT { get; set; }
  [JsonInclude]
  public int[] FoodGathered { get; set; }
  [JsonInclude]
  public int[] MeatRaw { get; set; }
  [JsonInclude]
  public int[] MeatCooked { get; set; }
  public override void OnLoading()
  {
    var man = RationsManager.Instance;
    man.CantinaWaterPct = CantinaWaterPCT;
    man.HydrationPct = HydrationPCT;
    CopyManagedToNativeList(man.FoodGathered, FoodGathered);
    CopyManagedToNativeList(man.MeatRaw, MeatRaw);
    CopyManagedToNativeList(man.MeatCooked, MeatCooked);
  }

  public override void OnSaving()
  {
    var man = RationsManager.Instance;
    CantinaWaterPCT = man.CantinaWaterPct;
    HydrationPCT = man.HydrationPct;
    FoodGathered = [.. man.FoodGathered];
    MeatRaw = [.. man.MeatRaw];
    MeatCooked = [.. man.MeatCooked];
  }
}
