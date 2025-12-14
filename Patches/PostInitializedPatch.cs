// Decompiled with JetBrains decompiler
// Type: Utilla.Patches.PostInitializedPatch
// Assembly: Utilla, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FDD08D98-E155-49FA-85BC-1930928C3BAA
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Gorilla Tag\BepInEx\plugins\Utilla\Utilla.dll

using HarmonyLib;

#nullable disable
namespace Utilla.Patches;

[HarmonyPatch(typeof (GorillaTagger), "Start")]
internal static class PostInitializedPatch
{
  public static void Postfix() => Events.Instance.TriggerGameInitialized();
}
