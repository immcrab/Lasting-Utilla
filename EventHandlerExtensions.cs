// Decompiled with JetBrains decompiler
// Type: Utilla.EventHandlerExtensions
// Assembly: Utilla, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FDD08D98-E155-49FA-85BC-1930928C3BAA
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Gorilla Tag\BepInEx\plugins\Utilla\Utilla.dll

using System;
using UnityEngine;

#nullable disable
namespace Utilla;

public static class EventHandlerExtensions
{
  public static void SafeInvoke(this EventHandler handler, object sender, EventArgs e)
  {
    foreach (EventHandler invocation in handler?.GetInvocationList())
    {
      try
      {
        if (invocation != null)
          invocation(sender, e);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex);
      }
    }
  }

  public static void SafeInvoke<T>(this EventHandler<T> handler, object sender, T e) where T : EventArgs
  {
    foreach (EventHandler<T> invocation in handler?.GetInvocationList())
    {
      try
      {
        if (invocation != null)
          invocation(sender, e);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex);
      }
    }
  }
}
