using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using System.Windows.Input;

namespace BlackScreens.CustomHotkeys
{
    public sealed class AppSettings
    {
        public Hotkey AllScreens { get; set; } = new Hotkey { Modifiers=HotkeyModifiers.Control|HotkeyModifiers.Alt, Key=Key.F12 };
        public List<Hotkey> Screens { get; } = new List<Hotkey>();
        public bool HideCursor { get; set; } = true;
        public bool MinimizeToTray { get; set; } = true;
        public bool StartMinimized { get; set; } = false;
        public AppSettings(){ for(int i=0;i<8;i++) Screens.Add(new Hotkey{Modifiers=HotkeyModifiers.Alt,Key=i<6?(Key)((int)Key.D1+i):Key.None}); }
    }
    public static class SettingsStore
    {
        private static string Folder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"BlackScreens.CustomHotkeys");
        private static string FilePath => Path.Combine(Folder,"settings.xml");
        public static AppSettings Load()
        {
            var s=new AppSettings(); if(!File.Exists(FilePath)) return s;
            try
            {
                var x=XDocument.Load(FilePath).Root;
                s.AllScreens=Hotkey.Parse((string)x.Element("AllScreens"),s.AllScreens);
                s.HideCursor=(bool?)x.Element("HideCursor")??true;
                s.MinimizeToTray=(bool?)x.Element("MinimizeToTray")??true;
                s.StartMinimized=(bool?)x.Element("StartMinimized")??false;
                int i=0; foreach(var e in x.Element("Screens")?.Elements("Hotkey")??new XElement[0]) { if(i<s.Screens.Count)s.Screens[i]=Hotkey.Parse(e.Value,s.Screens[i]); i++; }
            }
            catch { }
            return s;
        }
        public static void Save(AppSettings s)
        {
            Directory.CreateDirectory(Folder);
            new XDocument(new XElement("Settings",
                new XElement("AllScreens",s.AllScreens.Serialize()),
                new XElement("HideCursor",s.HideCursor),
                new XElement("MinimizeToTray",s.MinimizeToTray),
                new XElement("StartMinimized",s.StartMinimized),
                new XElement("Screens",s.Screens.ConvertAll(h=>new XElement("Hotkey",h.Serialize()))))).Save(FilePath);
        }
    }
}
