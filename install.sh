#!/bin/bash
# Install files after the dependencies in README.md have been installed.
# Does not change network settings, autologin, power settings or other users.
set -euo pipefail
[[ $EUID == 0 ]] || { echo 'Run as root.' >&2; exit 1; }
cd -- "$(dirname -- "$0")"
id tv >/dev/null 2>&1 || { echo 'Create the non-root tv user first: adduser tv' >&2; exit 1; }
for cmd in google-chrome startx openbox xdotool xprop python3; do
  command -v "$cmd" >/dev/null || { echo "Missing $cmd; see README.md" >&2; exit 1; }
done
url=${1:-}
# Keep addresses local; validate scheme and reject controls/userinfo.
python3 - "$url" <<'PY'
import sys, urllib.parse
u=sys.argv[1]
if u:
    p=urllib.parse.urlsplit(u)
    if p.scheme not in ('http','https') or not p.hostname or p.username or p.password or any(ord(c)<33 for c in u):
        sys.exit('Use a valid HTTP(S) URL without credentials or whitespace.')
PY
backup=$(mktemp -d /var/backups/eglupe-tv.XXXXXXXX)
chmod 700 "$backup"
for f in /home/tv/.xinitrc /etc/opt/chrome/policies/managed/eglupe-tv.json /etc/eglupe-tv/jellyfin.url; do
  if [[ -e "$f" ]]; then cp -a --parents "$f" "$backup"; fi
done
install -d -m 755 /opt/eglupe-tv/menu /etc/eglupe-tv /etc/opt/chrome/policies/managed
install -m 644 menu/{index.html,style.css,menu.js} /opt/eglupe-tv/menu/
install -m 644 config/openbox.xml /opt/eglupe-tv/openbox.xml
install -m 755 bin/eglupe-tv-go /usr/local/bin/eglupe-tv-go
printf '%s\n' "$url" > /etc/eglupe-tv/jellyfin.url
chmod 644 /etc/eglupe-tv/jellyfin.url
python3 - "$url" <<'PY'
import json,sys
from pathlib import Path
Path('/opt/eglupe-tv/menu/config.js').write_text('window.EGLUPE_TV = '+json.dumps({'jellyfin':sys.argv[1]})+';\n', encoding='utf-8')
PY
install -m 644 config/chrome-policy.json /etc/opt/chrome/policies/managed/eglupe-tv.json
install -o tv -g "$(id -gn tv)" -m 755 config/xinitrc /home/tv/.xinitrc
printf 'Installed. Backups: %s\nLog in as tv on the physical console and run startx.\n' "$backup"
