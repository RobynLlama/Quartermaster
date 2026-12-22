using System;

namespace Quartermaster.Systems;

public static partial class VitalitySystem
{
  public const int MaxPermille = 990;
  internal readonly record struct VitalityCurveBand(int MaxTake, int PermilleRatio);

  //There are probably better ways to do this but I hate math
  internal static readonly VitalityCurveBand[] VitalityCurve = [
    new(5, 0),
    new(15, 2),
    new(20, 4),
    new(40, 10),
    new(20, 15)
  ];

  public static int ComputeVitalityPermille()
  {
    var inverseVitality = 100 - VitalityStat;
    var permille = 0;

    foreach (var item in VitalityCurve)
    {
      if (inverseVitality < 1)
        break;

      var take = Math.Min(inverseVitality, item.MaxTake);
      permille += take * item.PermilleRatio;
      inverseVitality -= take;
    }

    return Math.Min(MaxPermille, permille);
  }
}
