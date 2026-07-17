using System;
using System.Windows.Input;

namespace BlackScreens.CustomHotkeys
{
    [Flags]
    public enum HotkeyModifiers : uint { None = 0, Alt = 1, Control = 2, Shift = 4, Win = 8 }

    public sealed class Hotkey
    {
        public HotkeyModifiers Modifiers { get; set; }
        public Key Key { get; set; }
        public bool Enabled => Key != Key.None;
        public override string ToString()
        {
            if (!Enabled) return "Не назначено";
            string s = "";
            if ((Modifiers & HotkeyModifiers.Control) != 0) s += "Ctrl + ";
            if ((Modifiers & HotkeyModifiers.Alt) != 0) s += "Alt + ";
            if ((Modifiers & HotkeyModifiers.Shift) != 0) s += "Shift + ";
            if ((Modifiers & HotkeyModifiers.Win) != 0) s += "Win + ";
            return s + Key;
        }
        public string Serialize() => ((uint)Modifiers) + ":" + (int)Key;
        public static Hotkey Parse(string value, Hotkey fallback)
        {
            try { var p=value.Split(':'); return new Hotkey { Modifiers=(HotkeyModifiers)uint.Parse(p[0]), Key=(Key)int.Parse(p[1]) }; }
            catch { return fallback; }
        }
    }
}
