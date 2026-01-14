using System;
using System.Collections.Generic;
using System.Text;
using static WinLand.Core.WindowsApi;

namespace WinLand.Core
{
    public static class HookManager
    {
        private static WinEventDelegate _procForegroundDelegate;
        private static WinEventDelegate _procNameChangeDelegate;
        private static WinEventDelegate _procObjectShowDelegate;

        public static void CreateForegroundHook(WinEventDelegate callbackFunction)
        {
            _procForegroundDelegate = callbackFunction;

            IntPtr hook = SetWinEventHook(EVENT_SYSTEM_FOREGROUND, EVENT_SYSTEM_FOREGROUND, IntPtr.Zero, _procForegroundDelegate, 0, 0, WINEVENT_OUTOFCONTEXT);
        }

        public static void CreateNameChangeHook(WinEventDelegate callbackFunction)
        {
            _procNameChangeDelegate = callbackFunction;

            IntPtr hook = SetWinEventHook(EVENT_OBJECT_NAMECHANGE, EVENT_OBJECT_NAMECHANGE, IntPtr.Zero, _procNameChangeDelegate, 0, 0, WINEVENT_OUTOFCONTEXT);
        }

        public static void CreateObjectShowHook(WinEventDelegate callbackFunction)
        {
            _procObjectShowDelegate = callbackFunction;

            IntPtr hook = SetWinEventHook(EVENT_OBJECT_SHOW, EVENT_OBJECT_SHOW, IntPtr.Zero, _procObjectShowDelegate, 0, 0, WINEVENT_OUTOFCONTEXT);
        }
    }
}
