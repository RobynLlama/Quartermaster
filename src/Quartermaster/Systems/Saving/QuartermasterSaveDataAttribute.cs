using System;

namespace Quartermaster.Systems.Saving;

[AttributeUsage(AttributeTargets.Class)]
public class QuartermasterSaveDataAttribute(string saveID) : Attribute
{
  public readonly string SaveID = saveID;
}
