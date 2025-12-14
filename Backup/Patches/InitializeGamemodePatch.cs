// Decompiled with JetBrains decompiler
// Type: Utilla.Patches.InitializeGamemodePatch
// Assembly: Utilla, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FDD08D98-E155-49FA-85BC-1930928C3BAA
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Gorilla Tag\BepInEx\plugins\Utilla\Utilla.dll

using GorillaGameModes;
using GorillaNetworking;
using HarmonyLib;
using System;
using UnityEngine;

#nullable disable
namespace Utilla.Patches;

[HarmonyPatch(typeof (GorillaComputer), "InitializeGameMode", new Type[] {})]
internal class InitializeGamemodePatch
{
  internal static bool Prefix(GorillaComputer __instance)
  {
    if (__instance.didInitializeGameMode)
      return false;
    string str = PlayerPrefs.GetString("currentGameMode", ((GameModeType) 1).ToString());
    __instance.leftHanded = PlayerPrefs.GetInt("leftHanded", 0) == 1;
    __instance.OnModeSelectButtonPress(str, __instance.leftHanded);
    __instance.didInitializeGameMode = true;
    return false;
  }
}
