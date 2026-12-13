# EglupeNet TV for Windows — experimental 0.1.0

**Status:** prototype, not yet tested on a physical Windows PC. The Linux edition remains on the main branch.

## Quick installation

1. Download the Windows preview artifact from the [Windows build workflow](https://github.com/andrejsboka/eglupe-tv/actions/workflows/windows-build.yml?query=branch%3Awindows). Extract the single EglupeNet-TV-Setup.exe. The executable is unsigned; verify its SHA-256 against the build artifact. Use only a computer you administer.
2. Run the EXE, approve UAC as your existing administrator. Enter the Jellyfin HTTP(S) address (optional) and a unique password (at least 12 characters) for the new local TV account. Check automatic sign-in if you want the dedicated TV startup. Confirm the warning.
3. Restart Windows. The standard TV account should sign in automatically; the scheduled task starts Edge and the menu. Sign in to Netflix, YouTube (optional) and Jellyfin manually once. Do not sign in with an administrator's Microsoft account. Streaming credentials remain in the TV user's normal persistent Edge profile.
4. F4 Home, F5 Netflix, F6 YouTube, F7 Jellyfin. Use Ctrl+Alt+F12 to leave TV mode. The controller also has a notification-area menu. To start it again in the TV account: Win+R, enter `"C:\Program Files\EglupeNet TV\EglupeNet-TV-Setup.exe" /tv`.
5. If necessary use Win+P > Second screen only, and select HDMI audio in Windows sound settings. The controller attempts to move Edge to the first non-primary monitor; display and audio selection are not forced system-wide.
6. For maintenance, hold Shift during logoff/restart to bypass Windows auto sign-in, then choose your administrator. Run Setup again to update the Jellyfin URL or restore automatic sign-in (enter TV's current password). "Disable TV startup" disables our autologon and removes the task; it does not delete TV or its browser profile. Sign out of TV; an administrator may then remove the installation directory manually. Do not delete the account/profile until you have exported anything needed.

## Security / scope

Windows 10/11 x64, local account, Edge already installed, .NET Framework 4.x. Intended for personally administered non-domain PCs. Existing unrelated TV accounts and existing autologon configurations are refused on first installation. AutoAdminLogon uses the Windows LSA DefaultPassword secret, not a plaintext registry password. Local administrators can recover the secret; anyone with physical access may use the TV account and its streaming sessions. No passwords are sent to GitHub or stored in config files. The TV task runs interactively as a standard user, never elevated. UAC, Explorer, Defender, updates, existing accounts and system shell are not replaced. Windows 10 requires applicable security servicing/ESU; unsupported devices should not be exposed to untrusted networks. Existing sign-in policy, password policy or domain configuration can prevent auto sign-in. Administrator sign-in can change Winlogon's default user; rerun Setup if automatic sign-in needs restoration.

## Build from source

On a Windows x64 machine with .NET Framework 4.8, run `powershell -NoProfile -File windows/build.ps1` from the checkout. The build reuses the Linux HTML/CSS/JS menu as embedded resources and produces dist/EglupeNet-TV-Setup.exe. No AutoHotkey or separate installer is required. The executable contains the setup UI and the non-elevated runtime. The build workflow compiles but does not execute setup on the CI machine.

## Acceptance tests (all pending physical Windows validation)

- Clean install and reboot: TV is a local standard user; administrator remains accessible.
- Task runs only when TV logs in; F4–F7 navigate an existing Edge window; close Edge then F4.
- Netflix/Widevine/PlayReady as supported by Edge, YouTube Live for 2–3 hours, Jellyfin, HDMI picture and sound.
- Confirm cookies survive restart; test service sign-in prompts and F11.
- Exit via Ctrl+Alt+F12; hold Shift for administrator; disable TV startup, reboot and verify normal sign-in.
- Confirm no plaintext DefaultPassword registry value is created and no password appears in the task or configuration.

Known limitations: unsigned preview, hotkeys use normal Edge fullscreen and keyboard focus rather than locked-down kiosk; if Edge becomes unresponsive F4 may not recover it. The controller uses the dedicated account's normal Edge profile and copies only navigation URLs to the clipboard. No auto-restart loop, no automatic service sign-in, no automatic audio switching, no unattended OS install. Setup refuses a pre-existing TV account unless created by this installation. If initial setup fails after creating the account, inspect any remaining installation files before retrying. Do not treat this as a hardened kiosk or a production-ready appliance.

See [Microsoft documentation on automatic logon](https://learn.microsoft.com/en-us/sysinternals/downloads/autologon) and [LSA password storage](https://learn.microsoft.com/en-us/windows/win32/secauthn/protecting-the-automatic-logon-password).
