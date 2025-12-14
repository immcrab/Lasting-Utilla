// Decompiled with JetBrains decompiler
// Type: Utilla.Utils.RoomUtils
// Assembly: Utilla, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FDD08D98-E155-49FA-85BC-1930928C3BAA
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Gorilla Tag\BepInEx\plugins\Utilla\Utilla.dll

using System;
using System.Linq;

#nullable disable
namespace Utilla.Utils;

[Obsolete]
public static class RoomUtils
{
  public static string RoomCode;

  internal static string RandomString(int length)
  {
    Random random = new Random();
    return new string(Enumerable.Repeat<string>("ABCDEFGHIJKLMNOPQRSTUVWXYZ", length).Select<string, char>((Func<string, char>) (s => s[random.Next(s.Length)])).ToArray<char>());
  }
}
