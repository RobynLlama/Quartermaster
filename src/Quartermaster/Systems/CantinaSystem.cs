namespace Quartermaster.Systems;

public static partial class CantinaSystem
{
  public static int PlayerWaterStored { get; internal set; } = 950;
  public static readonly int PlayerWaterMax = 950;
  public static readonly int DrinkSize = 190;

  public static bool CantinaNeedsRefill => PlayerWaterStored < PlayerWaterMax;
  public static void RefillCantina()
  {
    QuickTextUI.Instance.SetText("You refill your cantina");
    PlayerWaterStored = PlayerWaterMax;
  }

  public static bool CanDrinkWater => PlayerWaterStored >= DrinkSize;
  public static void DrinkFromCantina()
  {
    PlayerWaterStored -= DrinkSize;
  }

  public static void ResetSystem() => PlayerWaterStored = PlayerWaterMax;

  public static void UpdateCantinaPCT() =>
    RationsManager.Instance.CantinaWaterPct = CanDrinkWater ? 100f : 0f;

  public static void UpdateRationsSubMenu() =>
    RationSubMenuUI.Instance.SubMenuItemCountTexts[1].text = $"{PlayerWaterStored}ml";
}
