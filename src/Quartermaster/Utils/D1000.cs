using System;

namespace Quartermaster.Utils;

public static partial class Utilities
{
  public static bool D1000Roll(int permille) =>
    Random.Shared.Next(1000) < permille;
}
