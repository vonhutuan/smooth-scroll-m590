# SmoothScroll M590

A lightweight, zero-dependency Windows system tray utility that turns the Logitech M590's notched wheel ticks into smooth, 120Hz trackpad-style scrolling with momentum and flick acceleration.

## Features
- **Zero external dependencies** — single-file C# compiled with Windows' built-in .NET Framework compiler (`csc.exe`).
- **Speed-dependent trackpad inertia** — slow scrolls are calm and stop crisply; fast flicks build strong kinetic momentum and coast smoothly at lower friction.
- **Click-to-brake** — clicking left/right/middle mouse button stops an active scroll coast immediately (just like touching a trackpad), without swallowing the click.
- **0% CPU when idle** — animation worker sleeps until you scroll and releases the 1ms timer when motion settles.
- **Trackpad & hi-res wheel safe** — sub-120 fractional scroll events pass straight through untouched.
- **Zoom shortcuts preserved** — holding `Ctrl` or `Alt` while scrolling bypasses smoothing.
- **Admin window safe** — detects elevated/protected windows (like Task Manager) and passes wheel events through so UIPI never blocks scrolling.
- **Single-instance** — launching twice won't create duplicate hooks.

## Usage
**Download:** Grab the prebuilt `SmoothScrollM590.exe` from the [GitHub Releases](https://github.com/vonhutuan/smooth-scroll-m590/releases) page (or build locally with `.\build.ps1`).

1. Run `SmoothScrollM590.exe`. A blue mouse-wheel icon appears in the system tray.
2. **Double-click** the tray icon to pause/resume smoothing (icon turns gray when paused).
3. **Right-click** the tray icon for:
   - **Enabled** — toggle smoothing on/off.
   - **Preset**:
     - `Trackpad (Default)` — balanced glide and responsiveness.
     - `Snappy` — quicker stop, crisp for coding/lists.
     - `Silky (Long Glide)` — longer momentum, slightly faster.
   - **Open config.ini** — edit settings in Notepad.
   - **Reload Config** — apply `config.ini` edits immediately without restarting.
   - **Start with Windows** — add/remove from `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`.
   - **Exit** — cleanly remove the hook and close.

## Tuning (`config.ini`)
- `TargetHz` — animation frame rate (default `120`).
- `BaseSpeed` — scroll distance multiplier for slow, deliberate notches (default `0.55`).
- `FlickGain` — extra kinetic momentum boost scaled by wheel spin speed (default `3.4`).
- `SlowFriction` — damping for slow nudges; higher = crisper stop (default `13.5`).
- `FlickFriction` — damping for fast flicks; lower = longer trackpad-style glide (default `4.2`).
- `AttackRate` — how quickly each notch ramps into velocity for a soft launch (default `32.0`).
- `StopVelocity` — velocity threshold where the gentle inertia tail finishes cleanly (default `12.0`).
- `SmoothHorizontal` — also smooth tilt/horizontal wheel scrolling (default `true`).
- `ExcludedProcesses` — comma-separated list of app names to skip (e.g., `cs2, valorant, blender.exe`).

## Rebuilding & Self-Test
```powershell
.\build.ps1
.\SmoothScrollM590.exe --selftest
```

## Browser Tip
Chrome and Edge have their own built-in smooth scrolling animation. If scrolling in your browser feels slightly "double-smoothed" or laggy, try disabling it at:
- Chrome: `chrome://flags/#smooth-scrolling`
- Edge: `edge://flags/#smooth-scrolling`
