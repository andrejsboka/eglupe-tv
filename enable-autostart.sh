#!/bin/bash
# Optional: run only after successful manual startx and local network/audio tests.
set -euo pipefail
[[ $EUID == 0 ]] || { echo 'Run as root.' >&2; exit 1; }
cd -- "$(dirname -- "$0")"
[[ -f /home/tv/.xinitrc && -f /opt/eglupe-tv/menu/index.html ]] || { echo 'Install first.' >&2; exit 1; }
# Existing DietPi startup settings should be set to Local Terminal/manual first.
if [[ -f /etc/systemd/system/getty@tty1.service.d/dietpi-autologin.conf ]]; then
  echo 'Disable existing DietPi autologin in dietpi-autostart before proceeding.' >&2; exit 1
fi
if [[ -e /home/tv/.bash_profile || -e /home/tv/.bash_login ]]; then
  echo 'Custom login profile detected: integrate the tty1 startx guard manually.' >&2; exit 1
fi
profile=/home/tv/.profile
if [[ ! -e "$profile" ]]; then install -o tv -g "$(id -gn tv)" -m 644 /dev/null "$profile"; fi
if grep -q 'startx' "$profile" && ! grep -q '^# BEGIN EGLUPENET TV$' "$profile"; then
  echo 'Existing startx entry detected; remove duplicate launch configuration first.' >&2; exit 1
fi
backup=$(mktemp -d /var/backups/eglupe-tv-autostart.XXXXXXXX)
chmod 700 "$backup"
cp -a --parents "$profile" "$backup"
mkdir -p /etc/systemd/system/getty@tty1.service.d
if [[ -e /etc/systemd/system/getty@tty1.service.d/eglupe-tv.conf ]]; then cp -a --parents /etc/systemd/system/getty@tty1.service.d/eglupe-tv.conf "$backup"; fi
if ! grep -q '^# BEGIN EGLUPENET TV$' "$profile"; then
cat >> "$profile" <<'PROFILE'

# BEGIN EGLUPENET TV
if [ "$(tty)" = /dev/tty1 ] && [ -z "${DISPLAY:-}" ]; then
    exec startx
fi
# END EGLUPENET TV
PROFILE
fi
install -m 644 config/getty.conf /etc/systemd/system/getty@tty1.service.d/eglupe-tv.conf
systemctl daemon-reload
systemctl enable getty@tty1.service
printf 'Autologin enabled for next boot. Backups: %s\nVerify: systemctl cat getty@tty1\nReboot only when ready.\n' "$backup"
