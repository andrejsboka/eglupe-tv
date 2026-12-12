#!/bin/bash
set -euo pipefail
cd -- "$(dirname -- "$0")/.."
for f in install.sh enable-autostart.sh bin/eglupe-tv-go; do bash -n "$f"; done
sh -n config/xinitrc
python3 - <<'PY'
import json, xml.etree.ElementTree as ET
json.load(open('config/chrome-policy.json'))
ET.parse('config/openbox.xml')
PY
if command -v node >/dev/null; then
  node --check menu/config.js
  node --check menu/menu.js
fi
printf 'Static syntax checks passed.\n'
