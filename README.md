# BlackScreens Custom Hotkeys v1.4.1

Community fork of [BlueBird67/BlackScreens](https://github.com/BlueBird67/BlackScreens).

The application places fullscreen black windows over selected displays and supports configurable global hotkeys.

## Features

- Separate hotkeys for individual displays
- Hotkey for all displays
- Black window mode
- Black window with temporary brightness reduction through DDC/CI
- Optional experimental DDC Power Off mode
- System tray support
- Start minimized to tray
- Persistent settings
- Windows installer

## Warning

`DDC Power Off` is experimental. Some monitors may not wake through software after this command and may require a power cycle. Test this mode on each monitor before regular use.

## Default hotkeys

- All displays: `Ctrl + Alt + F12`
- Display 1–6: `Alt + 1` through `Alt + 6`

## Build

Requirements:

- Windows 10/11
- Visual Studio 2022 Build Tools with .NET Framework 4.8 targeting pack
- Inno Setup 6

Run:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\build-installer.ps1
```

The installer is created in `dist`.

## License

GPL-3.0. Community fork based on BlueBird67/BlackScreens.
