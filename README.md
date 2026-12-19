# NFC Edge Panel

![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11-0078D6?logo=windows)
![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)
![Language](https://img.shields.io/badge/language-C%23-239120?logo=csharp)
![UI](https://img.shields.io/badge/UI-WinForms%20%2B%20Guna.UI2-red)
![License](https://img.shields.io/badge/license-MIT-blue.svg)
![Status](https://img.shields.io/badge/status-active-success)

> A modern, animated **red & black** Windows desktop panel for **emulator memory scanning and runtime patching** — with an AOB scanner, per-feature memory patches, teleport, ESP, and a persistent settings system.

---

## 📖 Table of Contents

- [Overview](#-overview)
- [Features](#-features)
- [Architecture](#-architecture)
- [Project Structure](#-project-structure)
- [Requirements](#-requirements)
- [Building](#-building)
- [Usage](#-usage)
- [Settings](#-settings)
- [Memory Engine](#-memory-engine)
- [UI & Theming](#-ui--theming)
- [Screenshots](#-screenshots)
- [Disclaimer](#️-disclaimer)
- [License](#-license)
- [Acknowledgements](#-acknowledgements)

---

## 🎯 Overview

**NFC Edge Panel** is a WinForms (.NET 9) desktop application built for **memory analysis and runtime patching** of Android emulators running on Windows (BlueStacks, MSI App Player, MuMu, Nox, LDPlayer, SmartGaga, etc.).

It attaches to a target emulator process, scans for an **Array-of-Bytes (AOB) pattern**, resolves a base address, and exposes toggleable **memory patches** (Aimbot, AimHead, MagicBullet, ESP) plus a **Teleport** coordinate writer.

The UI is a custom borderless **red/black** theme with animated aurora, particles, scanline and vignette effects, and a sidebar-navigated page system.

---

## ✨ Features

| Category | Details |
|---|---|
| **Emulator Discovery** | Auto-detects running emulators from a configurable process-name list (`HD-Player`, `MEmu`, `Nox`, `LdVBoxHeadless`, `SmartGaga`, `MSI-AppPlayer`, `aow_exe`). |
| **AOB Scanner** | Multi-threaded, chunked, chunk-overlap scanner with `??` (wildcard) and `!!` (non-zero) support, bounded by readable/writable/executable region flags. |
| **Base Address Injection** | Resolves the pattern match, stores the base address, and uses it for all subsequent patches. |
| **Feature Toggles** | Aimbot (0xF5 → 0xB5 copy), AimHead, MagicBullet, ESP — each applies a patch and **restores original bytes** on disable. |
| **Teleport** | Writes three `float` coordinates (X/Y/Z) at `base + TeleportOffset`. |
| **Player Info Page** | Shows attached process name, PID, handle, architecture (x86/x64), and resolved base address. |
| **Settings Persistence** | JSON at `%APPDATA%\NfcEdgePanel\settings.json` — AOB pattern, emulator list, per-feature offsets, teleport offset. |
| **Animated Background** | `BackgroundVfx` — aurora bands, glow blobs, moving grid, constellation particles, scanline, vignette (all phase-synced). |
| **Borderless UI** | Drag-anywhere window, custom close button, slide-in animations, animated nav indicator. |
| **Logging** | Timestamped activity log on the dashboard. |

---

## 🏗 Architecture

```text
┌──────────────────────────────────────────────────────────────┐
│                      LoginForm (Form1)                        │
│   Credential gate → opens MainForm                            │
└───────────────────────────┬──────────────────────────────────┘
                            │
                            ▼
┌──────────────────────────────────────────────────────────────┐
│                        MainForm                               │
│  Sidebar · Header · ContentHost (6 pages)                     │
│  ┌──────────┬──────────┬────────┬──────────┬──────────┬─────┐│
│  │Dashboard │  Main    │  ESP   │ Teleport │ PlayerID │Set- ││
│  │ (inject) │ (toggles)│        │          │          │tings││
│  └──────────┴──────────┴────────┴──────────┴──────────┴─────┘│
└───────────────────────────┬──────────────────────────────────┘
                            │
        ┌───────────────────┼────────────────────┐
        ▼                   ▼                    ▼
┌───────────────┐   ┌───────────────┐   ┌──────────────────┐
│   AppSettings │   │   UiAnimator  │   │  BackgroundVfx   │
│  (JSON load/  │   │  (timer-based │   │ (aurora, glow,   │
│   save)       │   │   animations) │   │  grid, particles)│
└───────────────┘   └───────────────┘   └──────────────────┘
                            │
                            ▼
┌──────────────────────────────────────────────────────────────┐
│                     TALHA_CHEATS.Talha                        │
│  OpenProcess · VirtualQueryEx · ReadProcessMemory ·           │
│  WriteProcessMemory · AoBScanMultithreadedWithTasks ·         │
│  GetCode (module+offset resolution) · WriteMemory (typed)     │
└──────────────────────────────────────────────────────────────┘
```

---

## 📂 Project Structure

```text
NfcEdgePanel/
├── Program.cs                  # Entry point → LoginForm
├── Form1.cs                    # LoginForm logic (credentials, status, sign-in)
├── Form1.Designer.cs           # LoginForm layout
├── MainForm.cs                 # Main window logic (nav, injection, toggles, patches)
├── MainForm.Designer.cs        # MainForm chrome (sidebar, header, content host)
├── MainForm.Pages.cs           # Builds the 6 content pages programmatically
├── TALHA MEM.cs                # Memory engine (P/Invoke, AOB scan, read/write)
├── AppSettings.cs              # JSON settings model + load/save
├── Theme.cs                    # Color palette, fonts, Guna2 styling helpers
├── BackgroundVfx.cs            # Animated background renderer
├── VfxPanel.cs                 # Guna2Panel that paints the VFX background
├── UiAnimator.cs               # Timer-driven slide/fade animations
├── WindowDrag.cs               # Borderless window drag helper
├── Properties/
│   └── Resources.resx          # Logo + icon resources
├── app.manifest                # UAC / DPI manifest
└── FirstPCPanel.csproj         # .NET 9 WinForms project file
```

---

## 📋 Requirements

| Requirement | Notes |
|---|---|
| **Windows 10 / 11 (x64)** | The project targets `net9.0-windows7.0` with `PlatformTarget=x64`. |
| **.NET 9 SDK** | Required to build. |
| **Administrator privileges** | Required at runtime for `OpenProcess` / `WriteProcessMemory`. |
| **Guna.UI2.WinForms 2.0.5.1** | Restored via NuGet. |
| **Target emulator** | One of the configured process names must be running. |

---

## 🔨 Building

```bash
git clone https://github.com/<your-username>/NfcEdgePanel.git
cd NfcEdgePanel
dotnet restore
dotnet build -c Release
```

Output: `bin/x64/Release/net9.0-windows7.0/FirstPCPanel.exe`

**Run as Administrator** — the memory engine requires elevated privileges.

---

## 🚀 Usage

1. **Launch the panel** as Administrator.
2. **Sign in** on the login screen.
3. Start your emulator (BlueStacks, MSI App Player, MuMu, etc.) and load the target game.
4. On the **Dashboard**, click **Inject Emulator**:
   - The panel finds a running emulator from the configured list.
   - It attaches, scans for the AOB pattern, and stores the base address.
5. Go to **Main** and toggle features (Aimbot, AimHead, MagicBullet). Each toggle:
   - Reads the original bytes,
   - Writes the patch,
   - Restores the original bytes when switched off.
6. Use **ESP** for the ESP patch, **Teleport** to write coordinates, and **Player ID** to inspect the attached process.
7. Open **Settings** to change the AOB pattern, emulator list, and per-feature offsets.

---

## ⚙ Settings

Stored at `%APPDATA%\NfcEdgePanel\settings.json`.

| Key | Type | Default | Description |
|---|---|---|---|
| `AobPattern` | `string` | `FF 00 00 ... A5 43` | Byte pattern with `??` wildcards / `!!` non-zero |
| `EmulatorProcesses` | `string[]` | 7 emulator names | Process names to search for |
| `FeatureOffsets.AimHead` | `long` | `0` | Offset from base for AimHead patch |
| `FeatureOffsets.MagicBullet` | `long` | `0` | Offset for MagicBullet patch |
| `FeatureOffsets.Esp` | `long` | `0` | Offset for ESP patch |
| `TeleportOffset` | `long` | `0` | Offset for the 3-float teleport writer |

> Offsets are **hex-encoded** in the UI (e.g. `1A2B` or `0x1A2B`) and stored as `long`.

---

## 🧠 Memory Engine

`TALHA_CHEATS.Talha` (in `TALHA MEM.cs`) provides:

- **Process attach** — `OpenProcess(pid)`, `CloseProcess()`, `IsAdmin()`, `Is64Bit` detection via `IsWow64Process`.
- **Module resolution** — caches loaded modules; supports `base+offset`, `module+offset`, and multi-deref chains (`base+0x10,0x20`).
- **AOB scanning** — `AoBScanMultithreadedWithTasks(start, end, pattern, readable, writable, executable, file, token)`:
  - Parses `??` wildcards and `!!` non-zero wildcards,
  - Iterates committed regions via `VirtualQueryEx`,
  - Reads in **128 KB chunks** with **pattern-length overlap**,
  - Caps concurrency via `SemaphoreSlim` to `CPU/2`,
  - Supports cancellation.
- **Typed writes** — `WriteMemory(code, type, value)` supports `byte`, `2bytes`, `bytes`, `int`, `float`, `double`, `long`, `string`.
- **Patch bookkeeping** — `MainForm.ApplyPatch` reads original bytes, stores them in `appliedPatches`, and `RestorePatch`/`RestoreAllPatches` write them back.

> ⚠️ The memory engine is **unsafe code** (`AllowUnsafeBlocks=true`) and requires Administrator privileges.

---

## 🎨 UI & Theming

`Theme.cs` defines the **red/black** design tokens and Guna2 styling helpers:

| Token | Color |
|---|---|
| `Background` | `#060608` |
| `Surface` / `SurfaceAlt` | `#111114` / `#18181C` |
| `Accent` | `#E53935` |
| `Success` / `Warning` | `#4CAF50` / `#FFC107` |

`BackgroundVfx.cs` renders an animated background using a shared `Stopwatch` clock:

- Slow layers (aurora, glow blobs, grid, vignette) are re-rendered every **10 frames**.
- Live layers (particles, scanline) are drawn every frame.
- Particles form faint constellation links when within 100 px.

`UiAnimator.cs` provides timer-based `SlideInFromRight`, `SlidePage`, and `SlideTo` using `EaseOutCubic`.

---

## 📸 Screenshots

| Login | Dashboard |
|---|---|
| ![Login](docs/screenshots/login.png) | ![Dashboard](docs/screenshots/dashboard.png) |

| Main (Toggles) | Settings |
|---|---|
| ![Main](docs/screenshots/main.png) | ![Settings](docs/screenshots/settings.png) |

*(Add your screenshots to `docs/screenshots/`.)*

---

## ⚠️ Disclaimer

This project is provided **for educational and research purposes only**. Memory patching and game modification may violate the terms of service of the target software. The authors are **not responsible** for any misuse, bans, or legal consequences. Use only on software you own or are authorized to test.

---

## 📄 License

Licensed under the **MIT License** — see [LICENSE](LICENSE).

---

## 🙏 Acknowledgements

- **Guna.UI2.WinForms** — modern WinForms controls.
- **.NET 9 / WinForms** — application platform.
- **All contributors** — for testing, feedback, and bug reports.

---

**Built with ❤️ and a lot of red.**
