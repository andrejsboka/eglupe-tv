# Troubleshooting / lessons from the first prototype

## Flash storage and boot

Use `df -h /`, `free -h`, and `lsblk -o NAME,SIZE,MODEL,TRAN,MOUNTPOINTS`. A 4 GB drive has little update headroom. Avoid a large persistent browser log; the revised startup logs to the runtime directory. The cache-size flag is a target, not a total browser-storage limit. A failing HDD was abandoned; use a healthy drive.

## Keyboard or mouse missing

Check `~/.local/share/xorg/Xorg.0.log` and `systemctl is-active dbus systemd-logind`. The original error was an inaccessible D-Bus socket followed by libinput permission errors. See installation guide; do not grant world-readable access to `/dev/input`.

## Wi-Fi / DHCP

The original Broadcom BCM43228 (14e4:4359) worked with `b43` and `firmware-b43-installer` but logged repeated beacon losses across two APs with one SSID. It also reportedly disconnected under Windows. A hardware issue, signal/interference or driver/power-management problem remained possible. Ethernet restored stable connectivity. Do not change routing or firewall rules automatically.

```sh
ip -br addr
ip route
iw dev wlan0 link
journalctl -b --no-pager | grep -Ei 'wlan0|dhcp|wpa_supplicant' | tail -80
```

Check DHCP, gateway, DNS and HTTPS in order. A Jellyfin server in another subnet requires appropriate routing and firewall access; sharing a subnet alone does not guarantee access. For the specific Broadcom adapter only, the original project used `firmware-b43-installer` (requires the appropriate Debian repository and internet). Do not install random drivers. A reversible diagnostic is `iw dev wlan0 set power_save off` after checking its current value. Use the correct local regulatory country.

## Browser starts repeatedly / opens duplicate tabs

Never put `google-chrome URL` in an unconditional `while true` loop. Chrome can hand the URL to an existing instance and exit, opening a new tab on every iteration. The revised X startup invokes Chrome once. The keyboard helper navigates the existing window with X11 events; it is intended for one normal Chrome window, not a locked kiosk or multiple windows. Popups, browser modal dialogs, site fullscreen modes and focus changes can interfere. Alt+Home and F11 are useful fallbacks. If a browser hangs completely, use a separate console or SSH to diagnose rather than launching a second instance.

```sh
journalctl -b -u getty@tty1 --no-pager
cat /run/user/$(id -u tv)/eglupe-tv.log
ps -u tv -o pid,ppid,etime,args
```

## Video playback and live streams

The original Ivy Bridge GPU reported H.264 hardware decoding via i965, but no VP9, HEVC or AV1 hardware decoding. This does not guarantee Chrome uses VA-API. YouTube Live uses evolving delivery mechanisms and shorter buffer near the live edge. One particular live stream stalled with AV1 and an empty buffer; no GPU hang or OOM appeared in the supplied kernel excerpt. The user reported changing browser performance settings; the exact settings were not recorded. Do not treat AV1 as a confirmed root cause.

Compare the same stream on a second device, inspect YouTube Stats for nerds (codec, current resolution, dropped frames, buffer health), try a lower resolution, close live chat, or move behind the live edge if DVR is available. `chrome://gpu` and `chrome://media-internals` are useful browser diagnostics. `top`, `free -h`, `df -h /`, and kernel logs help distinguish CPU, RAM, storage and driver issues. A codec-filtering extension can be tested separately, but may break streams lacking the permitted codec. No third-party extensions are installed by this repository.
