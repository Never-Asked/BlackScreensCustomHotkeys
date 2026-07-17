using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Input;
using System.Windows.Interop;

namespace BlackScreens.CustomHotkeys
{
    public sealed class HotkeyManager : IDisposable
    {
        private const int WM_HOTKEY = 0x0312;
        private readonly IntPtr _handle;
        private readonly HwndSource _source;
        private readonly Dictionary<int, Action> _actions = new Dictionary<int, Action>();
        private int _nextId = 100;
        [DllImport("user32.dll", SetLastError=true)] static extern bool RegisterHotKey(IntPtr hWnd,int id,uint fsModifiers,uint vk);
        [DllImport("user32.dll", SetLastError=true)] static extern bool UnregisterHotKey(IntPtr hWnd,int id);
        public HotkeyManager(System.Windows.Window window)
        {
            _handle = new WindowInteropHelper(window).Handle;
            _source = HwndSource.FromHwnd(_handle);
            _source.AddHook(WndProc);
        }
        public bool Register(Hotkey hotkey, Action action, out int id)
        {
            id = 0; if (hotkey == null || !hotkey.Enabled) return true;
            int newId = _nextId++;
            uint vk = (uint)KeyInterop.VirtualKeyFromKey(hotkey.Key);
            if (!RegisterHotKey(_handle,newId,(uint)hotkey.Modifiers,vk)) return false;
            _actions[newId]=action; id=newId; return true;
        }
        public void Clear()
        {
            foreach(var id in new List<int>(_actions.Keys)) UnregisterHotKey(_handle,id);
            _actions.Clear();
        }
        private IntPtr WndProc(IntPtr hwnd,int msg,IntPtr wParam,IntPtr lParam,ref bool handled)
        {
            if(msg==WM_HOTKEY && _actions.TryGetValue(wParam.ToInt32(),out var a)){ a(); handled=true; }
            return IntPtr.Zero;
        }
        public void Dispose(){ Clear(); _source?.RemoveHook(WndProc); }
    }
}
