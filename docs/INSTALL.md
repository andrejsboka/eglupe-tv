# Installation guide

Target: DietPi / Debian 13 x86-64. Commands below are run as root unless stated otherwise. Review before running on an existing machine; use a clean test installation if possible.

## Base system and graphics

```sh
apt update
apt install --no-install-recommends \
  xserver-xorg-core xserver-xorg-input-libinput xinit openbox \
  x11-xserver-utils x11-utils xdotool libgl1-mesa-dri \
  alsa-utils pulseaudio pulseaudio-utils fonts-dejavu-core \
  dbus dbus-user-session libpam-systemd python3 ca-certificates wget
```

For Intel Ivy Bridge (not a universal GPU recommendation):

```sh
apt install --no-install-recommends i965-va-driver vainfo
vainfo --display drm --device /dev/dri/renderD128
```

Install Chrome from its official Debian package:

```sh
cd /tmp
wget https://dl.google.com/linux/direct/google-chrome-stable_current_amd64.deb
apt install --no-install-recommends ./google-chrome-stable_current_amd64.deb
rm ./google-chrome-stable_current_amd64.deb
apt clean
```

Chrome installation may configure its update repository. Use a supported OS and maintain security updates. Check disk space before confirming APT transactions.

## Local session and permissions

On the original DietPi image, the system D-Bus service was not running and systemd-logind was masked. Xorg detected input devices but could not access them. The fix was:

```sh
systemctl unmask systemd-logind.service
systemctl enable --now dbus.socket
systemctl start systemd-logind.service
systemctl is-active dbus systemd-logind
```

If `tv` does not already exist:

```sh
adduser tv
```

The original prototype used membership in `video`, `render` and `audio`; use the active-seat access provided by logind where sufficient. Do not give the TV user sudo or broad `input` access. Never run Chrome as root or use `--no-sandbox`.

Reboot after initial session-service setup if necessary; log in on the physical console as `tv`.

## Install project files

From the repository directory as root, substitute your own Jellyfin server address. The example uses a reserved documentation address; do not copy it literally.

```sh
./install.sh 'http://192.0.2.10:8096/'
```

Or omit the address if you do not have a Jellyfin server. Re-run the installer with the correct URL to change both the menu and F7 shortcut. Generated configuration stays on the device. Existing `.xinitrc`, matching Chrome policy and Jellyfin URL are backed up. The deployment uses `/opt/eglupe-tv`, unlike the original prototype's `/home/tv/tv-menu`.

Log in as `tv` on the laptop console (not over SSH) and run:

```sh
startx
```

Check the display, mouse, keyboard, service links, and return keys. Do not enable automatic login until all basic tests pass.

## HDMI audio

With the graphical session running, list PulseAudio cards and sinks as the active user. As root over SSH:

```sh
runuser -u tv -- env XDG_RUNTIME_DIR=/run/user/$(id -u tv) pactl list cards
runuser -u tv -- env XDG_RUNTIME_DIR=/run/user/$(id -u tv) pactl list short sinks
```

Select the actual card and HDMI profile, then the actual sink. For the original Intel audio controller these were `alsa_card.pci-0000_00_1b.0`, `output:hdmi-stereo`, and `alsa_output.pci-0000_00_1b.0.hdmi-stereo` respectively. Use `pactl set-card-profile CARD PROFILE` and `pactl set-default-sink SINK` in the same user context. Confirm playback, not just device detection. Recheck after power cycling the TV.

## Optional autologin and recovery

Use only one startup mechanism. On DietPi, select the local terminal/manual option in `dietpi-autostart` first. Remove or disable old custom `startx` entries and old getty overrides if migrating the original prototype; inspect them and back them up before editing. Do not stack duplicate startup scripts.

```sh
./enable-autostart.sh
systemctl cat getty@tty1
```

Reboot when ready. The `tv` login profile starts X only on the physical `tty1`. On graphical-session exit, getty restarts after five seconds, with a limit of five starts in 60 seconds. This does not detect a hung-but-running browser. If the limit is reached, use another console (Ctrl+Alt+F2) or SSH as an authorised administrator, inspect the log, and run `systemctl reset-failed getty@tty1` before restarting it.

Disable autostart by removing `/etc/systemd/system/getty@tty1.service.d/eglupe-tv.conf` and the marked block from `/home/tv/.profile`, then `systemctl daemon-reload` and reboot when ready. Restore backed-up files if necessary. Do not use this on a device with other active desktop sessions without reviewing its login architecture.

## Optional power behaviour

Only if the device will be left connected to a television and has adequate ventilation, install the provided `config/logind-tv.conf` as `/etc/systemd/logind.conf.d/eglupe-tv.conf` (create the directory first), then reboot. This asks logind to ignore lid-close and idle actions. Xorg screen blanking is already disabled in the X startup script. Some hardware or desktop power managers can override behaviour; verify actual operation. To revert, remove the drop-in and reboot. BIOS power-on-after-AC-loss is hardware-specific; do not assume the TV controls the laptop's power through HDMI.
