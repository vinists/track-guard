# Track Guard

Track Guard prevents accidental double skips on Windows. It filters just two media keys, **Next Track** (`VK_MEDIA_NEXT_TRACK`) and **Previous Track** (`VK_MEDIA_PREV_TRACK`).

**Any device that sends those keys works.** You can use a keyboard, headset, macro pad, or remapped scroll wheel. No mouse is required. Track Guard runs in the background without a tray icon and starts when you sign in.

## How it works

The first press goes through immediately. Track Guard ignores repeats in the same direction until there's been a **300 ms** gap since the last press. Each repeat restarts the timer, so a burst of five quick steps skips just one song. Switching direction always works immediately.

All devices share the same timer. If you press Next on a keyboard just after sending Next from a headset, the second command can be filtered too. Ordinary scrolling, volume, play/pause, and other keys are unaffected. Controls that talk directly to a player without sending Windows media keys are outside the filter.

## How I use it

I mapped the side wheel on my Keychron M6 8K to **Next Track** and **Previous Track** in [Keychron Launcher](https://launcher.keychron.com/). A small flick sometimes registered twice and skipped right past the song I wanted. With the default 300 ms interval, I can flick the wheel once to skip a song and roll it back immediately if I change my mind.

## Installation

1. [Download the ZIP](https://github.com/vinists/track-guard/archive/refs/heads/main.zip) and extract it.
2. Double-click `Install.cmd` as your regular Windows user.
3. Try pressing **Next Track** twice quickly. You should hear a single skip.

The installer uses the Windows .NET Framework compiler to build the app, runs its tests, adds a shortcut to your Startup folder, and launches Track Guard. You can delete the extracted files afterward. Look for `TrackGuard.exe` in Task Manager to check that it's running.

## Adjust the interval

Press **Win+R** and open `%LOCALAPPDATA%\TrackGuard`. Create a file named `delay.txt` containing a single number in milliseconds. For example, use `150` for faster intentional skips or `500` for a longer gap. The accepted range is 0 to 2000. Zero disables filtering. Delete the file to restore the 300 ms default.

To apply a change, end `TrackGuard.exe` in Task Manager and launch it again from that folder, or sign out and back in.

## Update or uninstall

End `TrackGuard.exe` in Task Manager first.

- **Update** by running the latest `Install.cmd`. Your interval setting stays in place.
- **Uninstall** by opening `shell:startup` with **Win+R**, deleting the **Track Guard** shortcut, and deleting the installation folder.

If you installed the original release, updates reuse its existing folder and shortcut. To find your installation folder, right-click `TrackGuard.exe` in Task Manager and choose **Open file location**.
