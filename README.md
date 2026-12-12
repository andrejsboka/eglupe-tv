# EglupeNet TV

**An old laptop. A regular television. One red button to get home.**

EglupeNet TV is a low-cost, keyboard-first Smart TV interface designed for older adults and anyone who prefers simple, predictable navigation. It repurposes an existing laptop and television with lightweight Linux, a USB boot drive, large icons and familiar physical shortcuts.

A technically knowledgeable relative, volunteer or IT helper prepares and maintains the system. The aim is to make everyday viewing independent, without requiring the viewer to understand Linux, browser tabs or system settings.

![EglupeNet TV concept: an older viewer, a reused laptop and television, and a red Home key](docs/images/one_red_button_simple_viewing.png)

*AI-generated concept illustration of the intended viewing experience. It is not a photograph of the prototype; one-button recovery is a design goal, not a guarantee.*

## Why this project exists

For generations, watching television meant switching it on and choosing a channel. That familiar interaction is worth preserving.

Today, video is increasingly distributed across separate streaming services, websites and apps. A new Smart TV or streaming box may involve additional spending, setup, input selection, remote controls and unfamiliar menus. These options work well for many households, but they are not equally affordable or comfortable for everyone.

An existing television and a retired laptop may be enough. Rather than replacing useful equipment, EglupeNet TV tries to make today's digital content approachable through a single, familiar starting point.

Netflix, YouTube, Jellyfin and other services already offer their own content-selection interfaces. The challenge this project addresses is reaching those services, moving between them and finding the way back. It does not attempt to redesign the services themselves.

The project has two equally important audiences:

- **The viewer:** an older adult, or anyone who values predictable everyday navigation.
- **The technical helper:** a relative, volunteer or IT enthusiast who prepares the device, selects useful links and maintains the system.

The objective is to minimise the need for help during ordinary viewing, not to eliminate technical maintenance.

See [Social purpose and design principles](docs/DESIGN.md) for the broader vision and success criteria.

## Prototype interface

![Home screen, rendered from the repository's HTML](docs/screenshots/home.png)

*Reduced-size browser-rendered preview of the repository interface, not a photograph of the original laptop.*

## The red button

Mark F4 with a red sticker. If the viewer gets lost while browsing, this key is intended to return to the familiar home screen. F5–F7 provide shortcuts to individual services. A mouse remains available for navigating their websites.

The Home action should take the viewer directly to a known starting point, regardless of browsing history or the current service. It should not depend on recognising an icon inside a particular website, repeatedly pressing Back or knowing which browser tab is active.

The red sticker should also carry a clear label or tactile marker; colour alone is not sufficient for everyone.

This is a design goal, not a guarantee of recovery from every hardware, network or browser failure. The current prototype still depends on a responsive browser and X11 session. Making recovery more reliable is a development priority.

| Key | Action |
| --- | --- |
| F4 (red sticker) | Return to EglupeNet TV home |
| F5 | Netflix |
| F6 | YouTube |
| F7 | Jellyfin |
| Arrows / Enter | Select and open a tile |
| Esc | Exit video fullscreen where supported |
| Alt+Home | Browser home page (alternative) |
| Alt+F4 | Close the window; autostart can restart the session |

## What you need

- An old x86-64 laptop or PC and a television with a compatible video connection (HDMI in the tested setup).
- A healthy USB drive. The original prototype ran from 4 GB; 16 GB or more is preferable for updates and browser data.
- A wired USB keyboard, ideally with clearly marked keys, and optionally a mouse. Wired devices avoid battery and pairing problems.
- A stable internet connection for online streaming and local network access for Jellyfin.
- A technical helper for initial setup, updates and troubleshooting. Streaming subscriptions are separate.

A dedicated USB installation can leave the original operating system untouched. Set the appropriate boot mode and boot order, then start from the prepared drive.

## Design principles

- One familiar home screen with large, high-contrast tiles.
- One browser window; normal navigation uses the same tab rather than launching a new Chrome instance.
- A dedicated non-root user, no desktop suite, no web server, no database.
- Optional automatic login and bounded recovery when the graphical session exits. Avoid continuous browser launch loops.
- Keep network settings and personal media-server addresses outside the repository.
- Adapt the menu to the viewer: preferred websites, local media, favourite channels and services. The current menu has three services; additional tiles can be added by editing its HTML.

## Prototype status — December 2026

The original prototype ran on DietPi 10.9.3 (Debian 13 Trixie, x86-64, legacy BIOS), on a Dell laptop with Intel Ivy Bridge graphics (8086:0166), 3.7 GiB RAM and a 4 GB USB flash drive. The working installation occupied about 2.2 GiB with about 1.4 GiB free at one checkpoint. Chrome, Xorg, Openbox and HDMI audio worked. The user used labelled function keys for easier navigation. Ethernet was more stable than the built-in Broadcom Wi-Fi. A particular YouTube live stream had playback issues; no single root cause was confirmed.

This repository is a **reconstructed and simplified v0.1 prototype**, not an exact disk image or a copy of the running laptop. The revised menu and scripts have not yet been end-to-end tested on that laptop. Other Debian systems are plausible targets, not verified compatibility claims. No guarantee of streaming resolution, codec availability or commercial service support. Netflix requires a valid subscription and compatible DRM. This is an independent project, not affiliated with DietPi or the streaming services. It is not a certified accessibility solution.

## Installation

1. Download the appropriate **Native PC Live Image** from [DietPi](https://dietpi.com/#download) for BIOS/CSM or UEFI. Write it to a dedicated drive using your preferred image writer. Verify the device model, capacity and unmounted state first: writing an image overwrites its contents. Keep your original operating system on a separate disk.
2. Boot DietPi, finish first-time setup, change default passwords and establish stable networking. Ethernet is preferred for the first test. Enable SSH only if required; do not expose it to the internet.
3. Follow [the installation guide](docs/INSTALL.md) to install the small Xorg/Openbox/Chrome stack, enable session services, test HDMI, then install the project files. Use `install.sh` only after reviewing it.
4. Test manually as user `tv` with `startx` on the laptop console. Test every shortcut and service. Only then enable optional autologin and recovery. No system configuration changes are required merely to preview the menu.

For technical notes, see [Troubleshooting](docs/TROUBLESHOOTING.md) and [Test checklist](docs/TESTING.md).

## Repository contents

- `menu/`: offline HTML/CSS/JavaScript home screen.
- `bin/eglupe-tv-go`: keyboard navigation inside the existing Chrome window.
- `config/`: X session, Openbox, Chrome policies, bounded getty recovery, optional lid handling.
- `install.sh`: deploys project files, preserves selected previous files in `/var/backups`.
- `enable-autostart.sh`: optional local `tty1` autologin. Does not restart the running console.
- `docs/`: deployment notes, troubleshooting, test checklist, rendered screenshot.

## Roadmap

- Make the Home action reliable from every supported viewing state; assess recovery from a frozen browser separately.
- Reduce the number of steps between power-on and a favourite channel or service.
- Explore direct shortcuts to favourite live channels, local media and other useful websites.

- Test the reconstructed installation on physical hardware and document the result.
- Add an easier way for the helper to configure favourite channels and websites.
- Explore a separate wired USB numeric keypad with large, labelled Home, navigation and service keys. This is not implemented in v0.1.
- Add photographs of the actual TV interface and labelled keyboard.
- Collect feedback from older viewers and their technical helpers.

## Help shape the project

Programming experience is not required to contribute useful feedback. Older viewers, family members, caregivers, volunteers, accessibility practitioners and Linux enthusiasts are welcome.

- [Share a viewing experience or suggest an improvement](https://github.com/andrejsboka/eglupe-tv/issues/new?template=viewer-feedback.md).
- [Report an installation or technical problem](https://github.com/andrejsboka/eglupe-tv/issues/new?template=technical-problem.md).
- [View existing issues and development ideas](https://github.com/andrejsboka/eglupe-tv/issues).

Please focus on real viewing situations: what the viewer wanted to watch, where the interaction became confusing, whether Home worked and whether help was needed. Feedback can be submitted by the viewer or their helper, with the viewer's consent where applicable. Do not include private information, credentials or identifiable photographs without permission.

## Privacy and security

Do not commit passwords, Wi-Fi configurations, browser profiles, cookies, DRM credentials, private addresses or raw system logs. Autologin is optional and gives anyone with physical access access to the TV browser session. Keep the `tv` account unprivileged, update the OS and Chrome, and consider a separate browser profile or device for streaming. A plain HTTP Jellyfin URL is suitable only on an appropriately trusted network; HTTPS is preferable when available.

## License

[MIT License](LICENSE) applies to the project's own code and documentation. Third-party software and service names remain subject to their own terms.
