using System;

namespace Quartermaster.Systems.Loadouts;

public static partial class LoadoutSystem
{
  internal static MeleeWeapon[] VCMelee =
  [
    MeleeWeapon.PaddyKnife, MeleeWeapon.PaddyKnife,
    MeleeWeapon.Machete, MeleeWeapon.Machete, MeleeWeapon.Machete,
    MeleeWeapon.Hoe, MeleeWeapon.Hoe,
    MeleeWeapon.BambooStick,
    MeleeWeapon.BambooSpear,
    MeleeWeapon.Hammer
  ];

  internal static Sidearm[] VCSidearms =
  [
    Sidearm.NagantRevolver, Sidearm.NagantRevolver,
    Sidearm.Mauser, Sidearm.Mauser, Sidearm.Mauser,
    Sidearm.TT33
  ];

  internal static Grenade[] VCGrenades =
  [
    Grenade.Molotov, Grenade.Molotov, Grenade.Molotov,
    Grenade.StickGrenade, Grenade.StickGrenade, Grenade.StickGrenade,
    Grenade.Dynamite,
    Grenade.M18_White_Smoke
  ];

  internal static Loadout VCInfantry =
    new RandomizedLoadout(
      "VC Infantry",
      VCMelee,
      VCSidearms,
      [
        MainWeapon.AK47, MainWeapon.AK47,
        MainWeapon.MAT_49, MainWeapon.MAT_49,
        MainWeapon.K50M, MainWeapon.K50M,
        MainWeapon.AKM, MainWeapon.MP40, MainWeapon.Owen_Gun],
      [SecondaryWeapon.RPG_7, SecondaryWeapon.RPG_2, SecondaryWeapon.RPG_2, SecondaryWeapon.Bow, SecondaryWeapon.Crossbow],
      VCGrenades
    );

  internal static Loadout VCAntiAir =
    new RandomizedLoadout(
        "VC Anti-Air Troop",
        VCMelee,
        VCSidearms,
        [
          MainWeapon.Owen_Gun, MainWeapon.AK47,
          MainWeapon.K50M,
          MainWeapon.MAT_49, MainWeapon.MAT_49,
          MainWeapon.MP40, MainWeapon.MP40],
        [SecondaryWeapon.SA_7_SAM],
        [.. VCGrenades, Grenade.M18_White_Smoke]
      );

  internal static Loadout VCRifleman =
    new RandomizedLoadout(
        "VC Rifleman",
        VCMelee,
        VCSidearms,
        [MainWeapon.SKS, MainWeapon.SKS, MainWeapon.MAS_36, MainWeapon.MAS_49],
        [SecondaryWeapon.RPG_7, SecondaryWeapon.RPG_2, SecondaryWeapon.RPG_2, SecondaryWeapon.Bow, SecondaryWeapon.Crossbow],
        VCGrenades
      );

  internal static Loadout VCSharpshooter =
    new RandomizedLoadout(
      "VC Sharpshooter",
      VCMelee,
      VCSidearms,
      [MainWeapon.Mosin_Nagant, MainWeapon.SVD_Dragunov],
      [
        SecondaryWeapon.RPG_2, SecondaryWeapon.RPG_7,
        SecondaryWeapon.RPG_2, SecondaryWeapon.RPG_7,
        SecondaryWeapon.Bow, SecondaryWeapon.TM46_Anti_Tank_Mine
      ],
      [.. VCGrenades, Grenade.M18_White_Smoke]
    );

  internal static Loadout VCHeavy =
    new RandomizedLoadout(
      "VC Heavy Support",
      VCMelee,
      VCSidearms,
      [MainWeapon.RPD, MainWeapon.RPD, MainWeapon.RPK, MainWeapon.RPK, MainWeapon.DP27, MainWeapon.DP27, MainWeapon.MG_34, MainWeapon.M60],
      [
        SecondaryWeapon.AmmoBox, SecondaryWeapon.AmmoBox,
        SecondaryWeapon.FuelJerrycan, SecondaryWeapon.FirstAidKit,
        SecondaryWeapon.Crossbow, SecondaryWeapon.RPG_7
      ],
      VCGrenades
    );

  public static readonly Loadout[] VCLoadouts = [
    VCInfantry, VCInfantry, VCInfantry, VCInfantry,
    VCRifleman, VCRifleman, VCRifleman,
    VCHeavy, VCHeavy, VCHeavy,
    VCSharpshooter, VCSharpshooter,
    new SingleLoadout(
      "VC Commando",
      MeleeWeapon.Machete_M1942,
      Sidearm.Nagant_Suppressed,
      MainWeapon.PPSh_41,
      SecondaryWeapon.PCR_25_Radio,
      Grenade.Mk3_HighExplosive
    )
  ];

  internal static MeleeWeapon[] USMelee =
  [
    MeleeWeapon.KaBar, MeleeWeapon.KaBar, MeleeWeapon.KaBar,
    MeleeWeapon.Machete_M1942, MeleeWeapon.Machete_M1942,
    MeleeWeapon.KaBar_T2,
  ];

  internal static Sidearm[] USSidearms =
  [
    Sidearm.M1911, Sidearm.M1911, Sidearm.M1911, Sidearm.M1911, Sidearm.M1911,
    Sidearm.NagantRevolver, Sidearm.NagantRevolver, Sidearm.NagantRevolver,
    Sidearm.Colt_Python
  ];

  internal static Grenade[] USGrenades =
  [
    Grenade.M26A1_Fragmentation, Grenade.M26A1_Fragmentation, Grenade.M26A1_Fragmentation,
    Grenade.M26A1_Fragmentation, Grenade.M26A1_Fragmentation, Grenade.M26A1_Fragmentation,
    Grenade.M34_WhitePhosphorous, Grenade.M34_WhitePhosphorous,
    Grenade.Mk3_HighExplosive, Grenade.Mk3_HighExplosive,
    Grenade.M18_White_Smoke,
  ];

  internal static Loadout USInfantry =
    new RandomizedLoadout(
      "US Infantry",
      USMelee,
      USSidearms,
      [
        MainWeapon.M16A1, MainWeapon.M16A1, MainWeapon.Car_15,
        MainWeapon.M16A1_XM148,
        MainWeapon.M1_Carbine, MainWeapon.L1A1
      ],
      [
        SecondaryWeapon.M79_GrenadeLauncher, SecondaryWeapon.M79_GrenadeLauncher, SecondaryWeapon.M79_GrenadeLauncher,
        SecondaryWeapon.M72_LAW, SecondaryWeapon.M72_LAW,
        SecondaryWeapon.Bow
      ],
      USGrenades
    );

  internal static Loadout USRifleman =
    new RandomizedLoadout(
      "US Rifleman",
      USMelee,
      USSidearms,
      [
        MainWeapon.M1_Garand, MainWeapon.M1_Garand,
        MainWeapon.M14, MainWeapon.M14,
        MainWeapon.MAS_36, MainWeapon.MAS_49
      ],
      [
        SecondaryWeapon.M79_GrenadeLauncher, SecondaryWeapon.M79_GrenadeLauncher, SecondaryWeapon.M79_GrenadeLauncher,
        SecondaryWeapon.M72_LAW,
        SecondaryWeapon.Bow, SecondaryWeapon.Bow
      ],
      USGrenades
    );

  internal static Loadout USAntiAir =
    new RandomizedLoadout(
      "US Anti-Air Troop",
      USMelee,
      [.. USSidearms, Sidearm.NagantRevolver],
      [
        MainWeapon.L1A1, MainWeapon.M16A1,
        MainWeapon.M3A1_GreaseGun,
        MainWeapon.M1_Carbine, MainWeapon.MAS_49,
        MainWeapon.M37_Ithaca
      ],
      [
        SecondaryWeapon.XM41E2_Redeye
      ],
      [.. USGrenades, Grenade.M18_White_Smoke]
    );

  internal static Loadout USSharpshooter =
    new RandomizedLoadout(
      "US Sharpshooter",
      USMelee,
      [.. USSidearms, Sidearm.NagantRevolver],
      [
        MainWeapon.M40, MainWeapon.M40, MainWeapon.M40,
        MainWeapon.Winchester_M70, MainWeapon.Winchester_M70,
        MainWeapon.PVS2_Starlight, MainWeapon.XM21
      ],
      [
        SecondaryWeapon.PCR_25_Radio, SecondaryWeapon.PCR_25_Radio,
        SecondaryWeapon.M79_GrenadeLauncher, SecondaryWeapon.M79_GrenadeLauncher,
        SecondaryWeapon.Bow, SecondaryWeapon.M72_LAW
      ],
      [.. USGrenades, Grenade.M18_White_Smoke]
    );

  internal static Loadout USHeavy =
      new RandomizedLoadout(
        "US Heavy Support",
        USMelee,
        [.. USSidearms],
        [
          MainWeapon.M63, MainWeapon.M63,
          MainWeapon.PPSh_41, MainWeapon.PPSh_41,
          MainWeapon.M63_X, MainWeapon.M63Carbine,
        ],
        [
          SecondaryWeapon.AmmoBox, SecondaryWeapon.AmmoBox,
          SecondaryWeapon.FuelJerrycan, SecondaryWeapon.FirstAidKit,
          SecondaryWeapon.PCR_25_Radio, SecondaryWeapon.PCR_25_Radio,
        ],
        [.. USGrenades, Grenade.Mk3_HighExplosive]
      );

  public static readonly Loadout[] USLoadouts = [
    USInfantry, USInfantry, USInfantry, USInfantry,
    USRifleman, USRifleman, USRifleman,
    USHeavy, USHeavy, USHeavy,
    USSharpshooter, USSharpshooter,
    new SingleLoadout(
      "US Special Forces",
      MeleeWeapon.Sabre,
      Sidearm.M1911_Commander,
      MainWeapon.M37_Ithaca_Riot,
      SecondaryWeapon.M79_ChinaLake,
      Grenade.Mk3_HighExplosive
    )
    ];

  public static Loadout RandomVCLoadout()
    => VCLoadouts[Random.Shared.Next(VCLoadouts.Length)];

  public static Loadout RandomUSLoadout()
    => USLoadouts[Random.Shared.Next(USLoadouts.Length)];
}
