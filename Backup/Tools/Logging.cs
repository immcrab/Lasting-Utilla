// Decompiled with JetBrains decompiler
// Type: Utilla.Tools.Logging
// Assembly: Utilla, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FDD08D98-E155-49FA-85BC-1930928C3BAA
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Gorilla Tag\BepInEx\plugins\Utilla\Utilla.dll

using BepInEx.Logging;

#nullable disable
namespace Utilla.Tools;

internal class Logging
{
  public static void Info(object data) => Utilla.Tools.Logging.Log(data);

  public static void Message(object data) => Utilla.Tools.Logging.Log(data, (LogLevel) 8);

  public static void Warning(object data) => Utilla.Tools.Logging.Log(data, (LogLevel) 4);

  public static void Error(object data) => Utilla.Tools.Logging.Log(data, (LogLevel) 2);

  public static void Fatal(object data) => Utilla.Tools.Logging.Log(data, (LogLevel) 1);

  public static void Log(object data, LogLevel level = 16 /*0x10*/)
  {
  }
}
