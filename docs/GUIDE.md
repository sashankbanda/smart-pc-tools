# Smart PC Tools - the full guide

Everything about the three tools, step by step. New here? The short version is in the [README](../README.md).

**Contents**

- [How every tool works](#how-every-tool-works)
- [Smart Transfer - copy or move your photos and files](#smart-transfer---copy-or-move-your-photos-and-files)
- [Smart Cleanup - free up space, tidy up a folder](#smart-cleanup---free-up-space-tidy-up-a-folder)
- [Smart Memory - make a slow PC faster](#smart-memory---make-a-slow-pc-faster)
- [Questions and problems](#questions-and-problems)
- [Where things are kept](#where-things-are-kept)
- [For advanced users](#for-advanced-users)

---

## How every tool works

- **One question per screen.** Click your answer - one click is enough - and the next question appears.
- **Back** is always at the bottom left, the next step always at the bottom right. The **Esc** key also goes back.
- The dark panel on the left shows **your choices so far**. Changed your mind? Click any of them to go back and change it.
- Before anything is deleted, moved or closed, you see a summary and confirm.

**Want an icon on your desktop?** Right-click the `.cmd` file and choose **Show more options > Send to > Desktop (create shortcut)**. Smart Transfer also has an *Add a desktop shortcut* link in its window.

---

## Smart Transfer - copy or move your photos and files

### Before you start

| Copying from | What to do first |
| --- | --- |
| **iPhone or iPad** | Install the free **[Apple Devices](https://apps.microsoft.com/detail/9np83lwlpz9k)** app from the Microsoft Store - Windows needs it to see an iPhone. You do not have to open it or sign in. Then plug in the iPhone, **unlock it**, and tap **Trust** if it asks. |
| **Android phone or tablet** | Plug it in with a cable that carries data (some cables only charge), **unlock it**, swipe down from the top of the screen, tap the **USB** notification and choose **File transfer**. Samsung phones also ask *"Allow access to phone data?"* - tap **Allow**. |
| **A folder or drive** (USB stick, SD card, external disk, another folder) | Nothing - just plug it in. |

### The steps

1. **From** - pick *iPhone*, *Android* or *A folder or drive*. The app finds your phone by itself; for a folder, click *Choose a folder...*.
2. **Save to** - pick a drive or a folder. Each drive shows how much free space it has.
3. **What** - for a phone, choose **Everything new** (recommended) or *Let me choose the folders*. Files that are already on your PC are skipped automatically, so nothing is copied twice.
4. **Originals** - **Keep them** (just copy), or **Remove them** to free up space on the phone (or to *move* a folder). Nothing is removed until every copy has been checked - and you confirm first.
5. **Start** - a summary of your choices, with how long it will take. Press **Start copying**.
6. **Copy and check** - the app copies, then **checks every single file** against the original. Your PC will not go to sleep meanwhile.
7. **Done** - if you chose to remove the originals, you confirm once more, and only files that passed the check are removed.

### Good to know

- **Pause or Stop at any time.** Need your phone back for a while? Pause, unplug, and carry on later. Everything copied so far is kept, and next time it continues where it stopped.
- **Phone unplugged or locked during copying?** The app waits. Plug it back in, unlock it, and it carries on by itself.
- **You can walk away.** If the phone stops sending files, the app gets it going again by itself - it tries again after a short pause, then after longer ones, for as long as it takes - and meanwhile tells you on screen what it is doing. A file that makes trouble is put aside and tried again after the others, so one bad file never holds up the rest.
- **You see every file.** *What is happening* lists each file as it is copied; if one fails, it says why in plain words. **Skip this file** leaves the current file for later. Files that could not be copied in the end are listed with the reason, and pressing *Continue copying* tries just those again.
- **Your photos are never changed.** They are copied exactly as they are, with their original dates.
- **Files from a folder go to the Recycle Bin** when you choose to remove them, so you can still get them back.

> [!WARNING]
> Removing photos from a phone cannot be undone from the PC. **If you use iCloud Photos, removing photos on the iPhone also removes them from iCloud** and your other Apple devices. Check *Settings > [your name] > iCloud > Photos* on the iPhone first. (On Android, photos already backed up to Google Photos stay in your Google Photos.)

---

## Smart Cleanup - free up space, tidy up a folder

When it opens, choose what you want to do.

### Free up space

1. **Where should I look?** - choose **My files** (recommended: Desktop, Documents, Downloads, Pictures, Videos, Music, plus temporary files and the Recycle Bin), a whole drive, or any folder.
2. **Looking** - it reads everything once. Nothing is changed.
3. **What can go** - a list of suggestions. The safe ones are already ticked. Click a suggestion to tick or untick it, or **See the files** to choose file by file. Below that, a chart shows **where your space goes**.
4. **Clean up** - a last look, then it cleans up.

| Suggestion | What it means | Ticked for you? |
| --- | --- | --- |
| Duplicate files | Exact copies of files you already have. One copy of each always stays. | Yes |
| Leftover junk | Downloads that never finished, and temporary files programs left behind. | Yes |
| Temporary files | Files in Windows' temporary folders that nothing needs any more. | Yes |
| Old installers | Setup files in Downloads older than a month. Your programs stay installed. | Yes |
| Empty folders | Folders with nothing in them. | Yes |
| Old downloads | Files in Downloads that have not changed for 3 months. | No - have a look first |
| Very large files | Your biggest files. | No - you choose |
| Recycle Bin | Files you deleted earlier. | No |

Removed files go to the **Recycle Bin**, so you can still put them back. Emptying the Recycle Bin (there is a button for it at the end) gives the space back for good.

**Never touched:** Windows, your programs, app settings, and files that are only stored in OneDrive's cloud.

### Organize a folder

1. Choose a messy folder - **Downloads** and **Desktop** are offered first.
2. Choose how to sort: **By type** (Pictures, Videos, Documents, Music...), **By date** (a folder per year and month), or **By type, then year**.
3. See exactly which files go where, then press **Sort**.
4. Changed your mind? Press **Undo** - every file goes back where it was. (You can also undo it later from the first screen.)

Only the loose files are sorted. Folders that are already there stay as they are, and so do shortcuts.

---

## Smart Memory - make a slow PC faster

When your PC has little memory (RAM) and too many apps are open, everything gets slow. Smart Memory shows how full the memory is - *Plenty free*, *Getting full* or *Nearly full* - and offers three things:

- **Close apps** - your open apps, biggest first. Tick the ones you don't need right now. They close as if you clicked their **X**, so they can still ask you to save your work. If an app stays open (probably asking you exactly that), you are told, and can force it closed if you want.
- **Startup apps** - apps that start by themselves every time you turn on the PC. Untick the ones you don't need straight away: they stay installed, and you can still open them whenever you like. **This is the lasting fix** for a slow start and a full memory.
- **Quick tidy-up** - asks every app to give back memory it is not using. Nothing is closed. It helps right before something heavy, like a game or a video call; the effect fades as apps get busy again.

**Never touched:** Windows itself, security software, and other people's apps on the same PC.

**Tip for browsers:** every open tab uses memory. Turn on **Memory Saver** - in Edge: *Settings > System and performance*; in Chrome: *Settings > Performance*.

---

## Questions and problems

| Problem | What to do |
| --- | --- |
| Nothing happens when I double-click a `.cmd` file | Make sure you extracted the ZIP first (**Extract All...**) - it does not work from inside the ZIP. |
| *"Windows protected your PC"* | Click **More info**, then **Run anyway**. To stop it from asking: before extracting, right-click the ZIP file, choose **Properties**, tick **Unblock**, and press **OK**. |
| My **iPhone** does not show up | Install **Apple Devices** from the Microsoft Store, unplug and plug back in, unlock the iPhone and tap **Trust**. Tapped *Don't Trust* by mistake? On the iPhone: *Settings > General > Transfer or Reset iPhone > Reset > Reset Location & Privacy*, then plug in again. |
| My **Android** phone does not show up | Choose **File transfer** in the phone's USB notification, and try another cable - many cables only charge. |
| The phone shows up, but empty | Unlock it and keep it unlocked. An iPhone with *Optimize iPhone Storage* keeps the originals in iCloud: choose *Download and Keep Originals* in *Settings > Photos* first. |
| *"The phone has stopped sending files"* | The app tries again by itself, so you can simply wait. To hurry it: unplug the phone, plug it back in and unlock it, or press **Try again now**. |
| Copying from an **iPhone** is slow, or files fail with *"could not hand this file over"* | The iPhone converts photos and videos while sending them. On the iPhone: *Settings > Apps > Photos > Transfer to Mac or PC > **Keep Originals***, then connect again. Faster, smaller, and the untouched originals. |
| I prefer a dark (or light) window | Every tool has a **Switch to the dark theme** link at the bottom left. It starts out the way Windows is set. |
| Some files *"need attention"* after the check | Press **Try again**. Those files are never removed from the phone. |
| I freed up space but the PC shows little difference | Removed files are in the **Recycle Bin** - empty it to get the space back. On an iPhone, also empty *Photos > Albums > Recently Deleted*. |
| I want to see what happened | Every tool has an **Open the activity log** link at the bottom left. |

## Where things are kept

| What | Where |
| --- | --- |
| Your copied files | The folder you chose |
| Proof that every file was checked (reports and fingerprints) | A hidden `.iphone-transfer` folder inside the folder you chose |
| The tools' activity logs | `%LOCALAPPDATA%\SmartTransfer\logs` (paste this into File Explorer's address bar) |
| Remembered choices | `%APPDATA%\SmartTransfer` |
| The list to undo a sorted folder | A hidden `.smart-organizer` folder inside that folder |

---

## For advanced users

### What is in this folder

| File or folder | What it is |
| --- | --- |
| `Smart Transfer.cmd`, `Smart Cleanup.cmd`, `Smart Memory.cmd` | The three tools - the only files you need to double-click |
| `app\` | The tools themselves (PowerShell and a little C#, compiled automatically when a tool starts) |
| `docs\` | This guide, and the pictures on the front page |
| `extras\` | The command-line iPhone copier (below) - not needed to use the tools |

Videos on YouTube: the [launch film](https://www.youtube.com/watch?v=kjYxsqB7BYU) (1 min), a [quick overview](https://www.youtube.com/watch?v=jpQi2nEWjB0) (under 2 min) and the [full tutorial](https://www.youtube.com/watch?v=vBA5Q2OQ9iE) (11 min, with chapters).

### The command-line iPhone copier

`extras\iphone-command-line\Copy-IPhoneMedia.ps1` copies photos off an iPhone from a PowerShell window or a scheduled task, with the same checks and resume.

- **`run.cmd`** - asks you a few questions (press Enter to accept a suggestion) and copies.
- **`scan.cmd`** - only shows what is on the phone; copies nothing.

Or pass everything as arguments, from inside `extras\iphone-command-line` (find your phone's path in File Explorer under **This PC**, for example `This PC\Apple iPhone\Internal Storage`):

```powershell
# see what is on the phone, copy nothing
powershell -ExecutionPolicy Bypass -File Copy-IPhoneMedia.ps1 "This PC\Apple iPhone\Internal Storage" -ScanOnly

# copy everything from 2026, keeping the month folders
powershell -ExecutionPolicy Bypass -File Copy-IPhoneMedia.ps1 "This PC\Apple iPhone\Internal Storage" "D:\Photos" -Folders "2026*"

# preview first, copy nothing
powershell -ExecutionPolicy Bypass -File Copy-IPhoneMedia.ps1 "This PC\Apple iPhone\Internal Storage" "D:\Photos" -Folders "2026*" -DryRun
```

| Option | What it does | Default |
| --- | --- | --- |
| `-Source` | `This PC\Apple iPhone\Internal Storage`, a month folder inside it, or a normal folder | asked |
| `-Destination` | Folder on the PC to copy into | asked |
| `-Folders` | Which month folders, e.g. `2026*,202508_*` | all |
| `-Extensions` | File types to copy; `*` for everything | `.MOV,.JPG,.HEIC,.PNG,.MP4` |
| `-DryRun` | Show what would be copied, write nothing | off |
| `-ScanOnly` | Only show what is on the phone | off |
| `-Flat` | Put every file directly in the destination | off |
| `-Yes` | Never ask, accept the defaults | off |

Exit codes: `0` all good, `1` could not start, `2` some files failed, `3` interrupted. The app and the script share the same fingerprint list (`manifest.csv`), so each recognises what the other copied.

### Testing the tools without real files

Each tool can click through every screen by itself and save a screenshot of each one. Test runs only ever touch test folders, test apps and a test registry key - never real files, real apps or real settings.

```powershell
powershell -STA -ExecutionPolicy Bypass -File app\SmartTransfer.ps1 -AutoPilot -SourceFolder C:\Test\Projects -Destination C:\Test\Out -AutoStopAfter Delete -ScreenshotDir C:\Test\shots
powershell -STA -ExecutionPolicy Bypass -File app\SmartTransfer.ps1 -AutoPilot -DemoPhone C:\Test\phone -Destination C:\Test\photos -AutoInterrupt -ScreenshotDir C:\Test\shots
powershell -STA -ExecutionPolicy Bypass -File app\SmartCleanup.ps1 -AutoPilot -Folder C:\Test\Mess -AutoDownloads C:\Test\Mess\Downloads -ScreenshotDir C:\Test\shots
powershell -STA -ExecutionPolicy Bypass -File app\SmartCleanup.ps1 -AutoPilot -Folder C:\Test\Mess\Downloads -AutoTask Organize -ScreenshotDir C:\Test\shots
powershell -STA -ExecutionPolicy Bypass -File app\SmartMemory.ps1 -AutoPilot -AutoTask Close -TestAppsFolder C:\Test\apps -ScreenshotDir C:\Test\shots
powershell -STA -ExecutionPolicy Bypass -File app\SmartMemory.ps1 -AutoPilot -AutoTask Startup -TestRegistryKey Software\SmartMemoryTest -ScreenshotDir C:\Test\shots
```

(`-DemoPhone` is a folder of month folders, like `202607_a`, that plays the part of an iPhone. Smart Cleanup's test folder must be outside `AppData`, where nothing is ever suggested.)
