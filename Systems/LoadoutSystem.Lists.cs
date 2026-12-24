using System;
using System.Collections.Generic;

namespace Quartermaster.Systems;

public static partial class LoadoutSystem
{
  public static readonly Loadout[] VCLoadouts = [
    new Loadout("VC AK Infantry",
      MeleeWeapon.PaddyKnife, Sidearm.Mauser, MainWeapon.AK47,
      SecondaryWeapon.RPG_2, Grenade.StickGrenade),
    new Loadout("VC MAT Infantry",
      MeleeWeapon.Machete, Sidearm.Mauser, MainWeapon.MAT_49,
      SecondaryWeapon.RPG_7, Grenade.Molotov),
    new Loadout("VC K50 Infantry",
      MeleeWeapon.Hoe, Sidearm.NagantRevolver, MainWeapon.K50M,
      SecondaryWeapon.RPG_2, Grenade.Dynamite),
    new Loadout("VC SAM Trooper",
      MeleeWeapon.Hoe, Sidearm.NagantRevolver, MainWeapon.MAT_49,
      SecondaryWeapon.SA_7_SAM, Grenade.StickGrenade),
    new Loadout("VC SKS Rifleman",
      MeleeWeapon.Machete, Sidearm.NagantRevolver, MainWeapon.SKS,
      SecondaryWeapon.RPG_2, Grenade.StickGrenade),
    new Loadout("VC MAS-36 Rifleman",
      MeleeWeapon.PaddyKnife, Sidearm.Mauser, MainWeapon.MAS_36,
      SecondaryWeapon.FuelJerrycan, Grenade.Molotov),
    new Loadout("VC Mosin Rifleman",
      MeleeWeapon.Hoe, Sidearm.NagantRevolver, MainWeapon.Mosin_Nagant,
      SecondaryWeapon.AmmoBox, Grenade.Molotov),
    new Loadout("VC RPD Squad Support",
      MeleeWeapon.Machete, Sidearm.Mauser, MainWeapon.RPD,
      SecondaryWeapon.RPG_7, Grenade.StickGrenade),
    new Loadout("VC DP7 Squad Support",
      MeleeWeapon.Hoe, Sidearm.NagantRevolver, MainWeapon.DP27,
      SecondaryWeapon.FirstAidKit, Grenade.Dynamite),
  ];

  public static readonly Loadout[] USLoadouts = [
    new Loadout("US M16 Infantry",
      MeleeWeapon.KaBar, Sidearm.M1911, MainWeapon.M16A1,
      SecondaryWeapon.M79_GrenadeLauncher, Grenade.M26A1_Fragmentation),
    new Loadout("US M1 Infantry",
      MeleeWeapon.KaBar, Sidearm.M1911, MainWeapon.M1_Carbine,
      SecondaryWeapon.M79_GrenadeLauncher, Grenade.Mk3_HighExplosive),
    new Loadout("US L1A1 Infantry",
      MeleeWeapon.Machete_M1942, Sidearm.NagantRevolver, MainWeapon.L1A1,
      SecondaryWeapon.M72_LAW, Grenade.M26A1_Fragmentation),
    new Loadout("US SAM Trooper",
      MeleeWeapon.KaBar, Sidearm.M1911, MainWeapon.M16A1,
      SecondaryWeapon.XM41E2_Redeye, Grenade.M18_White_Smoke),
    new Loadout("US M1 Rifleman",
      MeleeWeapon.KaBar, Sidearm.NagantRevolver, MainWeapon.M1_Garand,
      SecondaryWeapon.M79_GrenadeLauncher, Grenade.M34_WhitePhosphorous),
    new Loadout("US MAS-49 Rifleman",
      MeleeWeapon.KaBar, Sidearm.M1911, MainWeapon.MAS_49,
      SecondaryWeapon.FuelJerrycan, Grenade.Molotov),
    new Loadout("US M70 Rifleman",
      MeleeWeapon.KaBar, Sidearm.M1911_Commander, MainWeapon.Winchester_M70,
      SecondaryWeapon.PCR_25_Radio, Grenade.M26A1_Fragmentation),
    new Loadout("US M60 Squad Support",
      MeleeWeapon.Machete_M1942, Sidearm.Colt_Python, MainWeapon.M60,
      SecondaryWeapon.AmmoBox, Grenade.Mk3_HighExplosive),
    new Loadout("US PPSh Squad Support",
      MeleeWeapon.KaBar, Sidearm.NagantRevolver, MainWeapon.PPSh_41,
      SecondaryWeapon.FirstAidKit, Grenade.M26A1_Fragmentation),
  ];

  public static Loadout RandomVCLoadout()
    => VCLoadouts[Random.Shared.Next(VCLoadouts.Length)];

  public static Loadout RandomUSLoadout()
    => USLoadouts[Random.Shared.Next(USLoadouts.Length)];

  #region WeaponEnums
  public enum MeleeWeapon
  {
    None,
    KaBar,
    KaBar_T2,
    Machete_M1942,
    Sword,
    Sabre,
    Pickaxe,
    Baton = 10,
    Hammer,
    Bible,
    Barbell,
    Machete = 20,
    PaddyKnife,
    Hoe,
    BambooStick,
    BambooSpear
  }

  public enum Grenade
  {
    None,
    M26A1_Fragmentation,
    M34_WhitePhosphorous = 3,
    Mk3_HighExplosive,
    M18_White_Smoke,
    M18_Red_Smoke,
    M18_Yellow_Smoke,
    M18_Green_Smoke,
    Dynamite,
    StickGrenade = 20,
    Molotov
  }

  public enum Sidearm
  {
    None,
    M1911,
    M1911_Commander,
    Colt_Python,
    Mauser = 20,
    NagantRevolver,
    Nagant_Suppressed,
    TT33
  }

  public enum MainWeapon
  {
    None,
    /// <summary>
    /// Assault Rifle
    /// </summary>
    M16A1,
    /// <summary>
    /// LMG
    /// </summary>
    M60,
    M37_Ithaca,
    /// <summary>
    /// Scoped Rifle (Variable zoom, comp.to M70)
    /// </summary>
    M40,
    /// <summary>
    /// Scoped Rifle (Variable zoom, best rifle)
    /// </summary>
    XM21,
    /// <summary>
    /// LMG (Do not use)
    /// </summary>
    M63,
    /// <summary>
    /// (Do not use)
    /// </summary>
    M63Carbine,
    /// <summary>
    /// Rifle
    /// </summary>
    M14,
    M37_Ithaca_Riot,
    M2A17_Flamethrower,
    /// <summary>
    /// Scope rifle, starlight scope
    /// </summary>
    PVS2_Starlight,
    XM2_PeopleSniffer,
    /// <summary>
    /// Scoped Rifle (Fixed Zoom)
    /// </summary>
    Winchester_M70,
    M3A1_GreaseGun,
    Car_15,
    M1_Garand,
    M1_Carbine,
    L1A1,
    /// <summary>
    /// Australian Top-loader SMG
    /// </summary>
    Owen_Gun,
    AK47,
    SKS,
    /// <summary>
    /// LMG (big disk mag on top)
    /// </summary>
    DP27,
    /// <summary>
    /// scoped rifle
    /// </summary>
    SVD_Dragunov,
    /// <summary>
    /// Scoped rifle
    /// </summary>
    Mosin_Nagant,
    /// <summary>
    /// Boxy, cheap looking SMG
    /// </summary>
    MAT_49,
    /// <summary>
    /// LMG
    /// </summary>
    RPK,
    /// <summary>
    /// LMG
    /// </summary>
    MG_34,
    AKM,
    /// <summary>
    /// French Rifle, comes with tip grenades
    /// </summary>
    MAS_49,
    M134_Minigun,
    /// <summary>
    /// AR with underslung grenade launcher
    /// </summary>
    M16A1_XM148,
    /// <summary>
    /// Seems to be an M16 with something wrapped around the barrel
    /// </summary>
    M16A1_TapedBarrel,
    /// <summary>
    /// Unfinished, wrong mag model, do not use
    /// </summary>
    M16A1_DrumMag,
    /// <summary>
    /// Older french rifle, comes with tip grenades
    /// </summary>
    MAS_36,
    /// <summary>
    /// Old model automatic shotgun, never seen it in game
    /// </summary>
    Childers_SOW,
    /// <summary>
    /// AR, might be broken, do not use
    /// </summary>
    Kolt_wAR_15,
    /// <summary>
    /// LMG
    /// </summary>
    RPD,
    /// <summary>
    /// World War era drum mag fed machine gun
    /// Very good weapon
    /// </summary>
    PPSh_41,
    /// <summary>
    ///  Russian Anti-Materiel Rifle
    /// </summary>
    PTRD_41,
    /// <summary>
    /// Extended magazine RPD, unused?
    /// </summary>
    RPD_Mod,
    /// <summary>
    /// German World war era machine gun
    /// Haven't seen it in game
    /// </summary>
    MP40,
    K50M,
    K50M_DrumMag,
    /// <summary>
    /// M63 extended mag, do not use
    /// </summary>
    M63_X,
  }

  public enum SecondaryWeapon
  {
    None,
    M79_GrenadeLauncher,
    M79_ChinaLake,
    M72_LAW,
    M67_RecoillessRifle,
    XM202_Flash,
    M2_Mortar,
    M16_AntiPersonnelMine,
    FuelJerrycan,
    M18_ClaymoreMine,
    FirstAidKit,
    PCR_25_Radio,
    C4_Explosives,
    AN_PRC90Radio,
    Wrench,
    WeldingTorch,
    Bow,
    Sensor,
    AN_PPS4_GroundRadar,
    XM41E2_Redeye,
    RPG_7,
    SA_7_SAM,
    SapperCharge,
    RPG_2,
    Mortar_82mm,
    TM46_Anti_Tank_Mine,
    Crossbow,
    Camera,
    AT3_Sagger,
    AmmoBox = 30,
  }
  #endregion
}
