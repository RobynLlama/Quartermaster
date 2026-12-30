namespace Quartermaster.Utils;

public static partial class Utilities
{
  public static Faction GetPlayerFaction() =>
    GameManager.Instance.UnionFaction ? Faction.VIETNAM_REBELS : Faction.UNITED_STATES;
}
