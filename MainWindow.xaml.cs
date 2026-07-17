using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Forms = System.Windows.Forms;

namespace BlackScreens.CustomHotkeys
{
    public partial class MainWindow : Window
    {
        private AppSettings _settings;
        private HotkeyManager _manager;
        private readonly Dictionary<int,BlackoutWindow> _blackouts=new Dictionary<int,BlackoutWindow>();
        private Button _captureButton;
        private string _captureTarget;
        private Forms.NotifyIcon _trayIcon;
        private bool _allowExit;
        private bool _loaded;

        public MainWindow()
        {
            InitializeComponent();
            Loaded+=OnLoaded;
            Closing+=OnClosing;
            Closed+=OnClosed;
            StateChanged+=OnStateChanged;
            PreviewKeyDown+=OnPreviewKeyDown;
        }

        private void OnLoaded(object sender,RoutedEventArgs e)
        {
            _settings=SettingsStore.Load();
            HideCursorCheckBox.IsChecked=_settings.HideCursor;
            MinimizeToTrayCheckBox.IsChecked=_settings.MinimizeToTray;
            StartMinimizedCheckBox.IsChecked=_settings.StartMinimized;
            BuildScreenRows();
            RefreshLabels();
            _manager=new HotkeyManager(this);
            ApplyHotkeys();
            CreateTrayIcon();
            _loaded=true;
            if(_settings.StartMinimized) HideToTray();
        }

        private void CreateTrayIcon()
        {
            var menu=new Forms.ContextMenuStrip();
            menu.Items.Add("Открыть",null,(s,e)=>ShowFromTray());
            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add("Выход",null,(s,e)=>ExitApplication());
            _trayIcon=new Forms.NotifyIcon
            {
                Text="BlackScreens Custom Hotkeys",
                Icon=SystemIcons.Application,
                Visible=true,
                ContextMenuStrip=menu
            };
            _trayIcon.DoubleClick+=(s,e)=>ShowFromTray();
        }

        private void ShowFromTray()
        {
            Dispatcher.Invoke(()=>
            {
                Show();
                WindowState=WindowState.Normal;
                Activate();
                Topmost=true;
                Topmost=false;
                Focus();
            });
        }

        private void HideToTray()
        {
            Hide();
            ShowInTaskbar=false;
        }

        private void OnStateChanged(object sender,EventArgs e)
        {
            if(_loaded && WindowState==WindowState.Minimized && MinimizeToTrayCheckBox.IsChecked==true)
                HideToTray();
            else if(WindowState!=WindowState.Minimized)
                ShowInTaskbar=true;
        }

        private void OnClosing(object sender,CancelEventArgs e)
        {
            if(!_allowExit && _loaded && MinimizeToTrayCheckBox.IsChecked==true)
            {
                e.Cancel=true;
                HideToTray();
                StatusText.Text="Приложение продолжает работать в системном трее.";
            }
        }

        private void ExitApplication()
        {
            Dispatcher.Invoke(()=>
            {
                _allowExit=true;
                foreach(var w in _blackouts.Values.ToList()) w.Close();
                _blackouts.Clear();
                Close();
            });
        }

        private void OnClosed(object sender,EventArgs e)
        {
            _manager?.Dispose();
            if(_trayIcon!=null)
            {
                _trayIcon.Visible=false;
                _trayIcon.Dispose();
                _trayIcon=null;
            }
        }

        private void BuildScreenRows(){ ScreensPanel.Children.Clear(); var screens=Forms.Screen.AllScreens; for(int i=0;i<screens.Length;i++){ var b=new Border{Padding=new Thickness(12),BorderBrush=System.Windows.Media.Brushes.LightGray,BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(6),Margin=new Thickness(0,0,0,8)}; var g=new Grid(); g.ColumnDefinitions.Add(new ColumnDefinition()); g.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(210)}); g.Children.Add(new TextBlock{Text=$"Экран {i+1}: {screens[i].Bounds.Width}×{screens[i].Bounds.Height}",VerticalAlignment=VerticalAlignment.Center}); var btn=new Button{Name=$"ScreenHotkey{i}",Height=34,Tag=i.ToString()}; btn.Click+=HotkeyButton_Click; Grid.SetColumn(btn,1); g.Children.Add(btn); b.Child=g; ScreensPanel.Children.Add(b);} }
        private void RefreshLabels(){ AllHotkeyButton.Content=_settings.AllScreens.ToString(); for(int i=0;i<ScreensPanel.Children.Count;i++){ var btn=((Grid)((Border)ScreensPanel.Children[i]).Child).Children.OfType<Button>().First(); btn.Content=_settings.Screens[i].ToString(); } }
        private void HotkeyButton_Click(object sender,RoutedEventArgs e){ _captureButton=(Button)sender; _captureTarget=(string)_captureButton.Tag; _captureButton.Content="Нажми сочетание…"; _captureButton.Focus(); }
        private void OnPreviewKeyDown(object sender,KeyEventArgs e){ if(_captureButton==null)return; e.Handled=true; Key key=e.Key==Key.System?e.SystemKey:e.Key; if(key==Key.Escape){CancelCapture();return;} if(key==Key.Back){SetCaptured(new Hotkey{Key=Key.None});return;} if(key==Key.LeftCtrl||key==Key.RightCtrl||key==Key.LeftAlt||key==Key.RightAlt||key==Key.LeftShift||key==Key.RightShift||key==Key.LWin||key==Key.RWin)return; var mods=HotkeyModifiers.None; if((Keyboard.Modifiers&ModifierKeys.Control)!=0)mods|=HotkeyModifiers.Control; if((Keyboard.Modifiers&ModifierKeys.Alt)!=0)mods|=HotkeyModifiers.Alt; if((Keyboard.Modifiers&ModifierKeys.Shift)!=0)mods|=HotkeyModifiers.Shift; if((Keyboard.Modifiers&ModifierKeys.Windows)!=0)mods|=HotkeyModifiers.Win; SetCaptured(new Hotkey{Modifiers=mods,Key=key}); }
        private void SetCaptured(Hotkey h){ if(_captureTarget=="all")_settings.AllScreens=h; else _settings.Screens[int.Parse(_captureTarget)]=h; _captureButton=null; _captureTarget=null; RefreshLabels(); }
        private void CancelCapture(){ _captureButton=null;_captureTarget=null;RefreshLabels(); }
        private void Save_Click(object sender,RoutedEventArgs e){ _settings.HideCursor=HideCursorCheckBox.IsChecked==true; _settings.MinimizeToTray=MinimizeToTrayCheckBox.IsChecked==true; _settings.StartMinimized=StartMinimizedCheckBox.IsChecked==true; if(HasDuplicates()){StatusText.Text="Есть одинаковые хоткеи. Измени или очисти один из них.";return;} SettingsStore.Save(_settings); ApplyHotkeys(); StatusText.Text="Настройки сохранены и применены."; }
        private bool HasDuplicates(){ var all=new List<string>(); if(_settings.AllScreens.Enabled)all.Add(_settings.AllScreens.Serialize()); all.AddRange(_settings.Screens.Take(Forms.Screen.AllScreens.Length).Where(h=>h.Enabled).Select(h=>h.Serialize())); return all.Count!=all.Distinct().Count(); }
        private void ApplyHotkeys(){ _manager.Clear(); bool ok=true; int id; ok&=_manager.Register(_settings.AllScreens,ToggleAll,out id); var screens=Forms.Screen.AllScreens; for(int i=0;i<screens.Length;i++){ int n=i; ok&=_manager.Register(_settings.Screens[i],()=>ToggleScreen(n),out id);} StatusText.Text=ok?"Хоткеи активны.":"Не все хоткеи удалось зарегистрировать: сочетание занято другой программой."; }
        private void ToggleAll(){ bool any=_blackouts.Count>0; if(any){foreach(var w in _blackouts.Values.ToList())w.Close();_blackouts.Clear();} else for(int i=0;i<Forms.Screen.AllScreens.Length;i++)ShowBlackout(i); }
        private void ToggleScreen(int index){ if(_blackouts.TryGetValue(index,out var w)){w.Close();_blackouts.Remove(index);} else ShowBlackout(index); }
        private void ShowBlackout(int index){ var screens=Forms.Screen.AllScreens; if(index<0||index>=screens.Length)return; var w=new BlackoutWindow(screens[index],_settings.HideCursor); w.Closed+=(s,e)=>_blackouts.Remove(index); _blackouts[index]=w; w.Show(); }
        private void Reset_Click(object sender,RoutedEventArgs e){ _settings=new AppSettings(); HideCursorCheckBox.IsChecked=_settings.HideCursor; MinimizeToTrayCheckBox.IsChecked=_settings.MinimizeToTray; StartMinimizedCheckBox.IsChecked=_settings.StartMinimized; RefreshLabels(); StatusText.Text="Значения сброшены. Нажми «Сохранить», чтобы применить."; }
        private void Close_Click(object sender,RoutedEventArgs e)=>Close();
    }
}
