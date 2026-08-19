<div align="center">

# 🟢 WakeDot — Keep Windows Awake Without Moving the Mouse

**Still reading or watching? Your PC should stay awake.**

A tiny, portable Windows system tray app that helps prevent idle screen lock, screensaver interruptions, and sleep—without moving the mouse, changing power settings, or requiring administrator rights.

[简体中文](README.md) · **English**

![Windows](https://img.shields.io/badge/platform-Windows-0078D6?logo=windows&logoColor=white)
![C#](https://img.shields.io/badge/language-C%23-512BD4?logo=dotnet&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.x-512BD4)
![Zero Dependencies](https://img.shields.io/badge/dependencies-zero-success)
[![Latest Release](https://img.shields.io/github/v/release/JeyooZ/WakeDot?label=release)](https://github.com/JeyooZ/WakeDot/releases/latest)
[![MIT License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

`🔘 Gray: paused`　·　`🟢 Green: active`

**[⬇️ Download WakeDot.exe](https://github.com/JeyooZ/WakeDot/releases/latest/download/WakeDot.exe)**　·　[📖 Illustrated guide](output/pdf/WakeDot使用说明书.pdf)

</div>

---

## What is WakeDot?

You may know the moment:

- You are halfway through a long document, still reading but not touching the mouse — and Windows locks.
- You are watching a dashboard, render, build, or data job, step away for a drink — and come back to a password prompt.
- You are in a meeting, presentation, or remote session with little keyboard activity — and the lock screen interrupts the flow.
- You are downloading, compiling, rendering, or running a long Codex, Claude Code, or other coding-agent task — and do not want Windows to sleep halfway through.
- Your organization controls the idle timeout through Group Policy (GPO), so the setting cannot be changed by a standard user.

**WakeDot** is a small utility for those situations.

`Wake` means staying awake and `Dot` is the tiny tray indicator: **one green dot that keeps your PC awake.**

It stays quietly in the Windows notification area. When enabled, it sends an uncommon `F15` key event every 60 seconds so Windows sees recent user activity and does not trigger an idle-based screensaver or screen lock.

It does not move the mouse, open a window, connect to the internet, or require administrator rights. Turn it on when needed and turn it off when you are done.

If you are looking for a lightweight Windows keep-awake utility, a prevent-screen-lock tool, a no-cursor-movement mouse jiggler alternative, or a small portable alternative to Caffeine and PowerToys Awake, WakeDot is designed for that job.

> [!IMPORTANT]
> WakeDot simulates keyboard input and may bypass an organization-managed idle lock policy. It does not hide itself and cannot bypass every security product or policy. Use it only on systems you are authorized to control, and follow your organization's security requirements.

## ✨ Why it stays out of your way

- **One executable** — no installer, background service, or third-party dependency.
- **No cursor movement** — uses `F15` instead of visibly moving the mouse like a traditional mouse jiggler.
- **Clear tray status** — gray means paused; green means active.
- **Does not steal focus** — no visible character is typed and no application window is activated.
- **Optional launch at login** — stored in the current user's Run key; no admin rights required.
- **Remembers the last state** — can resume the keep-awake toggle on the next launch.
- **Single instance** — opening it twice does not create duplicate tray icons or input timers.
- **Fully offline** — no account, network request, analytics, advertising, or data collection.
- **Easy to audit** — the core application is a single, short C# source file.

## 🚀 Quick start

### 1. Get the app

Download the latest [WakeDot.exe](https://github.com/JeyooZ/WakeDot/releases/latest/download/WakeDot.exe), or open [GitHub Releases](https://github.com/JeyooZ/WakeDot/releases/latest) for release notes and the SHA-256 checksum file.

If you prefer to inspect and produce the executable yourself, follow the [Build from source](#build-from-source) section below.

### 2. Run it

Double-click `WakeDot.exe`. No main window will appear — that is expected. WakeDot goes directly to the Windows notification area.

If you cannot see the icon, select the `^` arrow near the clock to show hidden tray icons.

### 3. Right-click the icon and select “防锁屏”

The current interface uses Chinese menu labels:

| Tray status | Meaning |
| --- | --- |
| 🔘 Gray dot | WakeDot is paused; normal idle locking applies |
| 🟢 Green dot | WakeDot is active and sends F15 every 60 seconds |

You can also double-click the tray icon to toggle WakeDot quickly.

For a visual Chinese walkthrough, see the [illustrated WakeDot user guide](output/pdf/WakeDot使用说明书.pdf).

## 🖱️ Tray menu

| Menu item | What it does |
| --- | --- |
| **防锁屏** | Enables or pauses idle-lock prevention |
| **开机自启** | Launches WakeDot after you sign in to Windows |
| **退出** | Quits WakeDot and stops sending F15 |

### Start working automatically after login

Enable both **开机自启** and **防锁屏**. WakeDot remembers the active state, starts after the next Windows sign-in, and resumes automatically.

> [!NOTE]
> Launch at login stores the full path of the current `WakeDot.exe`. Disable it before moving the executable, then enable it again from the new location.

When upgrading from the former AntiLock name, the first WakeDot launch automatically migrates the saved toggle and launch-at-login entry, then removes the old registry names.

## ⚙️ How it works

Windows tracks how long it has been since the last user input. Many screensavers and automatic lock policies use this idle timer.

When WakeDot is enabled, it:

1. Sends one `F15` key-down and key-up pair through the native Windows `SendInput` API;
2. Repeats the pair every 60 seconds;
3. Stops immediately when paused or closed, without changing the screensaver timeout, lock timeout, or power plan.

`F15` is used because it is absent from most physical keyboards and rarely assigned by applications. Unlike a mouse jiggler, WakeDot does not move the pointer across the screen.

> A green icon means the WakeDot timer is active. It does not guarantee that Windows accepted the simulated input. Security software, privilege boundaries, or organizational policy may block `SendInput`, so verify the behavior in your own environment.

## 🆚 How it compares

| Method | Primary purpose | Moves the cursor? | Notes |
| --- | --- | --- | --- |
| Change screensaver or lock settings | Changes the timeout | No | May require permission or be controlled by GPO |
| Caffeine / `SetThreadExecutionState` | Prevents system or display sleep | No | May not reset a lock policy based on user idle time |
| Mouse jiggler | Simulates mouse activity | Usually | Some implementations support virtual movement |
| **WakeDot** | Resets idle time with F15 | **No** | Lightweight, tray-based, and easy to stop |

WakeDot is designed for “I am still here, but I am reading or watching” situations. It is not a presence-spoofing tool and does not promise to change how Teams, Slack, or other applications determine online status.

## 🔒 Privacy, permissions, and system changes

WakeDot is intentionally transparent:

- No network access or data upload;
- No access to files, the clipboard, browser data, or typed content;
- No service, driver, or scheduled task installation;
- No administrator rights required;
- No changes to Windows lock timeouts, screensaver settings, or power plans;
- Two current-user registry settings are used.

| Registry location | When it is written | Purpose |
| --- | --- | --- |
| `HKCU\Software\WakeDot` | At launch and when the state changes | Remembers the WakeDot toggle |
| `WakeDot` under `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` | When launch at login is enabled | Starts WakeDot after Windows sign-in |

Both locations are under the current user (`HKCU`) and do not require administrator rights.

## 🧹 Quit and remove completely

To pause WakeDot, right-click the tray icon and clear **防锁屏**.

To stop it completely, right-click the icon and select **退出**. Windows immediately returns to its normal idle-lock behavior.

To remove WakeDot and its saved settings:

1. Disable **开机自启** if it was enabled;
2. Select **退出**;
3. Delete `WakeDot.exe`;
4. Optionally remove the remembered toggle from Command Prompt:

```bat
reg delete "HKCU\Software\WakeDot" /f
```

If the executable was deleted before launch at login was disabled, remove the exact stale Run value with:

```bat
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Run" /v WakeDot /f
```

<a id="build-from-source"></a>

## 🛠️ Build from source

WakeDot uses the C# compiler included with .NET Framework. Visual Studio, NuGet, and third-party libraries are not required.

### Easiest method

On 64-bit Windows, double-click `build.bat`. A successful build creates `WakeDot.exe` in the same directory.

### Command-line build

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe ^
  /nologo /target:winexe /platform:anycpu ^
  /reference:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Windows.Forms.dll" ^
  /reference:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Drawing.dll" ^
  /out:WakeDot.exe WakeDot.cs
```

### Runtime and build requirements

- Windows 7 or later;
- .NET Framework 4.x;
- Windows 7 may require a separate .NET Framework 4.x installation;
- The current `build.bat` uses the 64-bit Framework compiler path and targets common 64-bit Windows environments.

## 📁 Project layout

```text
WakeDot/
├── WakeDot.cs                         # Entire application source
├── build.bat                           # One-click Windows build script
├── README.md                           # Chinese README
├── README_EN.md                        # English README
├── output/
│   └── pdf/
│       └── WakeDot使用说明书.pdf         # Illustrated Chinese user guide
├── LICENSE
└── .gitignore
```

## ❓ FAQ

<details>
<summary><strong>I double-clicked the exe and nothing happened.</strong></summary>

WakeDot intentionally has no main window. Check the notification area and its hidden `^` menu. If the application was blocked or the required runtime is unavailable, no tray icon will appear.

</details>

<details>
<summary><strong>Will it interfere with typing, video, or games?</strong></summary>

WakeDot does not move the cursor or type a visible character. However, `F15` is still a simulated keyboard event, and a small number of applications, games, or global hotkey tools may detect it. Pause or quit WakeDot if a conflict occurs.

</details>

<details>
<summary><strong>Can I use it during downloads, builds, renders, Codex, or Claude Code tasks?</strong></summary>

Yes. WakeDot is useful when you are watching or waiting for a long-running task but are not continuously using the keyboard or mouse. It reduces interruptions caused by idle locking or sleep; it cannot prevent the task itself from stopping because of network problems, application errors, or organizational policy.

</details>

<details>
<summary><strong>How is it different from Mouse Jiggler, Caffeine, or PowerToys Awake?</strong></summary>

Traditional mouse jigglers usually rely on mouse activity; WakeDot sends an uncommon `F15` input and never moves the cursor. Caffeine and PowerToys Awake commonly use system power requests to prevent sleep, while WakeDot primarily resets Windows user-idle time and focuses on screensavers and automatic locks triggered by inactivity.

</details>

<details>
<summary><strong>Why does Windows show an “Unknown publisher” warning?</strong></summary>

Executables from small open-source projects may trigger Windows SmartScreen or security software when they are not signed with a commercial code-signing certificate. Download only from this repository's Releases page, or review the source and build it yourself.

</details>

<details>
<summary><strong>Can company IT or monitoring software detect it?</strong></summary>

Yes. WakeDot has no concealment or monitoring-evasion features. Its process, Run registry value, and simulated input may all be visible to system management tools. Do not treat it as a stealth tool.

</details>

<details>
<summary><strong>Will it always prevent the screen from locking?</strong></summary>

No guarantee is possible. WakeDot primarily targets screensavers and lock mechanisms that rely on the Windows user-idle timer. It may not work against separate security agents, remote policies, or mechanisms that ignore simulated input.

</details>

## 🤝 Contributing

Issues and pull requests are welcome, especially for:

- Compatibility feedback from different Windows versions;
- More reliable status detection and error reporting;
- Build, release, and documentation improvements;
- Translations and corrections to the user guide.

When reporting a problem, include the Windows version, .NET Framework version, reproduction steps, and whether organizational policy or security software may be involved. Do not include confidential company information.

## 📄 License

WakeDot is available under the [MIT License](LICENSE).
