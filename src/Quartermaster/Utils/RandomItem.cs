using System;
using System.Collections.Generic;

namespace Quartermaster.Utils;

public readonly record struct WeightedItem<T>(T Value, double Weight);
public static partial class Utilities
{
  public static T PickOne<T>(this IEnumerable<WeightedItem<T>> items)
  {
    ArgumentNullException.ThrowIfNull(items);

    double total = 0;
    T? selected = default;

    foreach (var (value, weight) in items)
    {
      //do stupid things win stupid exceptions
      if (weight <= 0 || !double.IsFinite(weight))
        throw new InvalidOperationException("Invalid weight");

      total += weight;

      if (Random.Shared.NextDouble() * total < weight)
        selected = value;
    }

    return selected ?? throw new InvalidOperationException("Null return somehow");
  }
}
