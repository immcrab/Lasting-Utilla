// Decompiled with JetBrains decompiler
// Type: Utilla.Patches.GorillaLevelScreenPatch
// Assembly: Utilla, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FDD08D98-E155-49FA-85BC-1930928C3BAA
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Gorilla Tag\BepInEx\plugins\Utilla\Utilla.dll

using HarmonyLib;
using UnityEngine;

#nullable disable
namespace Utilla.Patches;

[HarmonyPatch(typeof (GorillaLevelScreen), "UpdateText")]
internal class GorillaLevelScreenPatch
{
  public static bool Prefix(GorillaLevelScreen __instance)
  {
    return Object.op_Implicit((Object) ((Component) __instance).GetComponent<MeshRenderer>());
  }
}
