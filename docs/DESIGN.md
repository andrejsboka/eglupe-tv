# Social purpose and design principles

## The problem is access, not a shortage of video services

Traditional television offered a familiar model: switch on, choose a channel, watch. Digital video is now spread across streaming platforms, websites, applications and devices. A new television or a streaming box can be a reasonable purchase, and some setups support a single remote, but extra costs and additional controls are real barriers for some households.

EglupeNet TV explores a different approach: reuse a working television, an old computer, a USB boot drive and inexpensive wired input devices. A technical helper sets it up once and maintains it. The viewer should be able to use it independently in everyday life.

The browser-based services already provide their own browsing experiences. Our responsibility is the layer between them: access, switching and recovery. The project is not intended to replace commercial services, remove their subscriptions or make every website accessible.

## A familiar root

The home screen is the stable starting point. Its tiles are chosen for the individual viewer, not for the developer. They can represent a service, a favourite live channel, a local media library or another frequently visited website.

**One action to return home.** The Home command should be independent of browsing history and the current service. It should not require navigating a settings menu, identifying an active tab, or pressing Back several times.

A labelled physical red key is the prototype's implementation. Colour is reinforced by a clear label and, where useful, a tactile marker. The viewer may also use a mouse. A wired keyboard or keypad avoids battery and pairing maintenance. A separate numeric keypad is a future option, not an existing feature.

## Design priorities

1. Reuse existing equipment and minimise incremental purchase costs. Compare electricity, maintenance and setup effort too; reusing an old PC is not always cheaper over its entire lifetime.
2. Power on to a familiar home screen. Minimise input switching and setup steps during ordinary use.
3. Keep navigation consistent: visible focus, large readable labels, direct shortcuts and a stable layout.
4. Let the viewer recover from mistakes without needing to understand browsers or operating systems.
5. Keep configuration and maintenance in the helper's hands, while leaving everyday choices to the viewer.
6. Avoid unnecessary software, intrusive prompts and unexpected changes. Do not trade away security updates or privacy for convenience.
7. Test with actual viewers, with their consent, rather than assuming all older adults have the same preferences or abilities.

## Recovery is a requirement, not just a keyboard shortcut

The current F4 implementation requests navigation in the existing browser. It works only when the necessary components are responsive. A crashed graphical session may be restarted by the optional bounded autostart mechanism. A frozen browser, modal dialog, failed network connection or loss of display can still prevent normal recovery.

The next design milestone is to define and test the recovery behaviour in these states. An offline home screen should remain useful even if online services fail. Any forced browser restart should be bounded, preserve the user's profile where practical and avoid data loss. Hardware failures may still require assistance.

## How to measure progress

Suggested usability targets (not yet measured):

| Scenario | Desired result |
| --- | --- |
| Start the device | Familiar menu appears without an ordinary login or system dialog |
| Select a favourite channel | Direct route from Home, with as few steps as practical |
| Get lost within a service | One Home key press returns to the familiar menu when the browser is responsive |
| Exit fullscreen video | Home works without needing to learn service-specific controls |
| Network unavailable | Home remains available locally; error and recovery options are understandable |
| Browser stops responding | A tested, bounded recovery route without creating duplicate windows |
| Everyday viewing | Fewer occasions requiring the technical helper |

Observe whether the viewer completes each task without prompting, the number of actions, and any need for help. Record actual behaviour and limitations, not only technical success. No numerical usability or savings claims are made without evidence.

## Further reading

- [W3C: Older users and web accessibility](https://www.w3.org/WAI/older-users/)
- [W3C: Making content usable for people with cognitive and learning disabilities](https://www.w3.org/TR/coga-usable/)

These are useful design resources, not certifications or endorsements of EglupeNet TV.

## Community

Feedback from viewers, relatives, volunteers and accessibility practitioners is as valuable as code contributions. Use the repository's [Issues](https://github.com/andrejsboka/eglupe-tv/issues) to report real difficulties and propose improvements. Share only information you have permission to publish.
