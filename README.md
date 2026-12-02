# Key Click

A tiny Windows 11 tray application that plays a sound every time you press a key
on the keyboard — like an old typewriter.

## Features

- Runs in the background as a system tray icon, no main window.
- Plays a sound on every physical key press.
- **Built-in default sound**: a synthesized old-typewriter key clack.
- **Custom sound**: right-click the tray icon → *Choose sound (.wav)...* and pick
  any `.wav` file. Your choice is remembered across restarts.
- **On/off switch**: right-click the tray icon → *Enabled* (or double-click the
  tray icon) to toggle the feature instantly.
- **Start with Windows**: optional, toggled from the tray menu (writes to
  `HKCU\...\CurrentVersion\Run`, per-user only).

## Privacy

The app does **not** log, store, or transmit anything you type. It only listens
for the key-down event and triggers a sound. Injected/synthesized key events
(other programs' automation) are ignored to avoid feedback loops.

## Build (no installs needed)

Windows ships with a C# compiler. Open the folder in Explorer, double-click:

```
build.cmd
```

This produces `KeyClick.exe` in the same folder. It targets .NET Framework 4.8,
which is already part of Windows 11 — nothing to install.

Alternatively, open `KeyClick.csproj` in Visual Studio 2019/2022 and build.

## Run

Double-click `KeyClick.exe`. An icon appears in the system tray (you may need to
click the `^` chevron to see it). Right-click it for the menu:

| Menu item | Action |
|---|---|
| Enabled | Toggle the typing sound on/off |
| Choose sound (.wav)... | Use your own sound file |
| Use default typewriter sound | Back to the built-in clack |
| Start with Windows | Launch automatically at login |
| Exit | Quit the app |

## Notes

- Only `.wav` files are supported (that's what the built-in Windows player uses).
- The sound restarts on each key press, so fast typing gives a rapid clacking
  rhythm — which is exactly the typewriter effect.
- Settings are stored in `%APPDATA%\KeyClick\settings.txt`.

## Project layout

```
KeyClick/
  Program.cs           entry point, single-instance guard
  KeyboardHook.cs      global low-level keyboard hook (WH_KEYBOARD_LL)
  TrayContext.cs       tray icon, menu, and app logic
  KeySound.cs          WAV loading and playback
  Settings.cs          settings persistence + autostart registry
  Resources/typewriter.wav   built-in default sound
  generate_typewriter_wav.py regenerates the default sound
  build.cmd            one-click build with the Windows built-in compiler
  KeyClick.csproj      Visual Studio / dotnet build project
```
