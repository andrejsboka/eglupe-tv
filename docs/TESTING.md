# Test checklist

## Verified in the original conversation

- DietPi boot from 4 GB USB on legacy BIOS, network and SSH.
- Xorg/Openbox and Chrome startup; input fixed by unmasking logind and starting D-Bus.
- H.264 decoding capability reported by `vainfo`; HDMI audio heard during ALSA test, HDMI profile subsequently selected in PulseAudio.
- User reported normal playback and using marked function keys; particular live stream caused a browser issue.

## Test the reconstructed repository on a physical device

- [ ] Manually start X as `tv` without sudo, one window opens at home.
- [ ] All three tiles navigate in the same tab; no duplicate tabs.
- [ ] F4 returns home from each service, including fullscreen video and after a mistaken navigation.
- [ ] F5/F6/F7 switch services from any other service; correct Jellyfin address.
- [ ] Arrow keys, Enter, mouse, and fallback Alt+Home work.
- [ ] HDMI audio after boot, and after TV off/on.
- [ ] Stable Ethernet, DNS, HTTPS, and Jellyfin connection.
- [ ] Netflix login and playback, YouTube VoD and live, Jellyfin playback.
- [ ] Reboot with autologin; verify one browser and recovery on normal close.
- [ ] Confirm bounded restart behaviour on deliberate failure and recovery from another console.
- [ ] Confirm adequate space, memory, temperature and ventilation.
- [ ] If optional lid settings applied, test closed-lid operation.
- [ ] Photograph the actual home screen and labelled keyboard (no personal details in frame).

The browser-rendered preview and static tests are not a substitute for these physical-device checks.

## Checks performed on the repository draft

- Shell, XML, JSON and JavaScript syntax checked.
- The HTML, CSS and JavaScript were combined in memory and rendered in a headless Chromium session. Initial focus, arrow-key navigation, unconfigured Jellyfin feedback and absence of a new-tab target on the YouTube link were checked.
- Direct `file://` navigation and local URL navigation were blocked by the test environment's browser policy. The screenshot is a rendered preview of the same source, not a physical-device test. Actual service navigation and Openbox hotkeys must be tested on DietPi.

Run `./tests/check-syntax.sh` for the static checks (Node is optional).
