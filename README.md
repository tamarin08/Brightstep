# Brightstep

[Website](https://tamarin08.github.io/Brightstep/) · [Windows installer](https://github.com/tamarin08/Brightstep/releases/latest/download/Brightstep-Setup.exe) · [All downloads](https://github.com/tamarin08/Brightstep/releases/latest) · [Unlicense](LICENSE)

Build the per-user Windows installer with Inno Setup 6 using setup.iss after running build.ps1. See [NOTICE](NOTICE) for third-party credits.

A portable offline self-study app for Windows 10/11 with .NET Framework 4.8. Run Brightstep.exe or build from source with .\build.ps1 in PowerShell. Run .\Brightstep.exe --test preview.png to exercise a temporary library and render the dashboard.

![Six-course example](preview.png)

Choose start for a single lesson. Notes save while you type. Use the circles beside lessons to complete or reopen them. Click a lesson to jump to it. A new library starts empty. Try demo opens an optional algebra course for review. Choose Manage to remove courses. Up to six courses fit in the library.

## Course studio

Choose **New course** or **Create a course**. Give it a title and add an activity. A title is enough for each activity. **Paste list** appends a plain-text outline. Use one title per line, optional module headings starting with # and a space, and optional resource links after a vertical bar.

    # Observation
    Look at the shape of a mug
    Draw the empty space inside its handle
    # Reflection
    Compare your drawing with the mug

Select an activity to edit its type, time, module, instructions, link or success criteria. Adding or duplicating inserts after the selection. Duplicates start without personal work. **Undo** reverses outline changes during this editing session. Text fields support normal text undo.

One unfinished draft is kept locally, separately from the library. **Resume draft** appears in My courses. Saving a course commits the edit. If the original content changed, recovery opens a separate copy. Library backups include archived courses but exclude the unfinished draft.

![Course studio](studio.png)

**Manage → Archive** frees an active slot and keeps the course on this device, including notes, scores and progress. **Archive → Restore** returns it to a free slot. **Study** starts with one matching activity per course, favoring the last unfinished selection. Turn off **One per course** for all matches.

## Course exchange

**Syllabus → Course check** flags missing instructions, readings without a link or PDF, and assignments, projects or quizzes without self-checks. It counts units with practice and lists those without it. These suggestions also appear before import. They do not check web availability or grade course quality.

**Week → Set study time** stores your recurring minutes for each weekday on this device. Today's and future days' capacity is reduced by the estimates of completed activities planned for those days. Past days have no remaining time. The balance includes unfinished work scheduled in the selected week across active courses. Unscheduled activities are counted separately. Nothing is moved automatically.

Writing in Focus and Study tools saves after 350 ms of inactivity or about two seconds of continuous typing. Navigation and normal close flush edits. Wait for the saved indicator before forcibly stopping the application.

Open **Today → Syllabus** to read the overview, time estimate and activities in order. **Edit course** changes the overview and lessons. **Save HTML** produces a standalone, printable document.

![Syllabus](syllabus.png)

Use **Share & export → Share course** to save a .brightstep file. This is plain UTF-8 JSON with lesson content and links. It excludes progress, grades, feedback, personal checklists, work and notes. Check your overview and instructions for personal information. The JSON option exports the same course with a .json extension. **Save personal copy** includes your course history. Library backups remain separate under Study.

Choose **Import** in a library with a free slot. Select a .brightstep or .json file or paste JSON, review the syllabus, then choose **Add course** or **Edit first**. The file contains links, not copies of external materials. Agents can write files directly in this format. Each lesson needs a title. Minutes default to 10 and must be between 1 and 1440.

```json
{"title":"Drawing","lessons":[{"unit":"Shape","title":"Draw a cup","minutes":5,"instructions":"Draw the outline without lifting the pencil. Compare the width and height to the original.","url":""}]}
```

Only HTTP and HTTPS links open in the default browser. Check destinations first. Online resources need connectivity. Completion is manual. Export one course at a time with or without notes and progress. Personal data lives in %LOCALAPPDATA%\Brightstep\library.json with the previous save in library.json.bak. Close the app before restoring a backup.

Remind me uses the installed Foul Imp agent when add_task is enabled. Choose a date and click add to send a one-time task, or copy the text. No automatic sync.
See [AGENTS.md](AGENTS.md) for the local JSON command interface, schema and teaching workflow. Build produces both Brightstep.exe and bright.exe. The outline shows completion and optional scores together.

The Theme menu previews Chromatic, Aero, Literary, Terminal, Aqua, Afterglow and Album. The selection persists in theme.txt. Use AI guide on My courses or run bright.exe guide to get a self-contained introduction.

## Appearance

Use the sun or moon beside Tutor to switch between light and dark. Brightstep remembers this preference across themes and restarts. Choose Theme or press Ctrl+T from My courses or Today. Escape or a click outside the gallery dismisses it. Escape from a lesson returns to Today. Responses and notes display their word count and save status. The gallery adapts the illustrated choices, active indicator, and hover behavior from Onion Type's AestheticPicker, ThemeArt and studio styles for WPF. All artwork renders offline.

![Theme gallery](themes.png)

Browse the example libraries for [Chromatic](preview.png), [Aero](aero.png), [Literary](literary.png), [Terminal](terminal.png), [Aqua](aqua.png) [Afterglow](afterglow.png) and [Album](album.png). The preview courses are test fixtures.

## Study desk and motion

Literary and Aqua offer grid and list layouts. The Up next panel opens an unfinished activity directly when the current one has been completed. The Windows controls are native WPF elements. No extra asset downloads are needed.

All themes have brief page transitions, progress animation and completion feedback. Choose Reduce motion in Appearance to turn them off. Brightstep also respects the Windows client-area animation preference.
## macOS and Linux

Download your platform artifact from [Desktop builds](https://github.com/tamarin08/Brightstep/actions/workflows/desktop.yml). Unzip the outer GitHub artifact. On macOS unpack the inner ZIP and open Brightstep.app. Apple silicon uses arm64 and Intel uses x64. The builds are ad hoc signed, without Apple notarization. On Debian or Ubuntu install the matching .deb with the graphical package installer. The portable tarball requires a distribution with working Chromium sandbox support.

The ports use Electron. From desktop/ with Node 24 run npm ci, npm test, npm start or npm run package. The agent interface is available with /Applications/Brightstep.app/Contents/MacOS/Brightstep --bright guide or brightstep --bright guide on Linux. In a checkout use node desktop/core.cjs guide. Libraries live in ~/Library/Application Support/Brightstep on Mac or $XDG_DATA_HOME/Brightstep (default ~/.local/share/Brightstep) on Linux. Export and import individual course JSON files to transfer learning history. The ports use clipboard reminders and have visual differences from Windows.

## Theme previews

Theme opens a live preview of the current page. Apply keeps the choice. Escape or Cancel restores the prior theme. Aero includes [five CC BY 4.0 works by 아사달](desktop/album/CREDITS.txt). Use the photo arrows to change artwork. Album uses smoked glass and [Lake McDonald by Jon Sullivan](https://commons.wikimedia.org/wiki/File:Lake_mcdonald_in_glacier_national_park_Montana.jpg) by default. Choose a personal folder of images to replace it. JPEG and PNG work across platforms. Brightstep displays images with a center crop and translucent overlays without filtering the original files. No personal photos are sent to a server.

## Study

Open Study to find activities across courses, search notes and work, filter by available minutes or let Pick one open the first matching unfinished activity. In a lesson, use Skip for now, the ten-minute timer or Scratchpad & steps. The scratchpad is shared across the library. A checklist belongs to one activity. Brightstep remembers the selected activity per course.

Study also offers library backup, restore and undo for the most recent course removal in this session. Backups contain private course data, progress, notes, checklists and scratchpad. Store them securely. They exclude wallpaper files and appearance settings. Restore replaces the library after confirmation.

## Study and share

Use Course studio to attach PDFs or add named links. Share & export offers a reusable course and a standalone HTML syllabus. Select Include PDFs only when you have permission. Review a revision in Syllabus → Update from file to keep your own progress. Study → Versions keeps up to 30 local snapshots. Use Back up library to move your library with PDFs.

Week plans are optional. Study → Notifications enables reminders for today's unfinished plans and the end of a ten-minute focus timer while Brightstep is open or minimized. The operating system can silence these alerts.

From Today or a lesson, press F11 (also Control+Command+F on Mac) for focused fullscreen. Escape exits. Use Ctrl (Command on Mac) with +, − or 0 to zoom or reset. Windows uses the system display scale.

## Tutor

Local is the default. Start Ollama on port 11434 or LM Studio's local server on port 1234, then enter a downloaded model's exact ID. Brightstep connects to 127.0.0.1 only in this mode. Use a local model to stay offline. No model is bundled.

Embed opens ChatGPT, Claude or Gemini. Agents opens ChatGPT Dots or Claude Duet. Copy and paste your question yourself. Agents → Grok Bot opens a draft in the installed app. Sign in, choose a primary Bot and leave the message box empty. Use Copy prompt for text over 1,000 characters. Review before sending. Use Open externally if a provider blocks embedded sign-in. Web logins may persist. Windows embedding needs Microsoft Edge WebView2 Runtime. The x64 Windows build downloads a pinned SDK at build time and needs its DLLs alongside the EXEs.

Use Embed for Claude, Gemini, ChatGPT or another HTTPS chat site. API Key connects directly to Claude, Gemini, Perplexity, DeepSeek, Groq, Mistral, OpenRouter, OpenAI or a custom HTTPS Chat Completions endpoint with separate API billing. Switching providers clears the key and separates the conversation and model settings. The key clears on closing the tutor. Codex runs the signed-in codex CLI on PATH in an ephemeral read-only session. Run codex login before first use. Local, API Key and Codex support follow-up questions. Enter sends, Shift+Enter inserts a line break and New chat clears the current thread. Chats are separate by mode, local server and model. The last 12 exchanges go with each new message. Closing Tutor clears these threads. Remote services may retain their own history. In Embed choose Custom site to open another chat provider. Only use a trusted HTTPS page and avoid URLs containing tokens because the address is saved on this device. Add activity inserts the course and activity titles, instructions and rubric for review. The tutor never automatically submits files, notes or grades.

### Updating and removing Brightstep

Open **Study → Updates & uninstall**. Only Check for updates contacts GitHub for the latest stable version. Downloads use the current platform and are checked against the release asset size and SHA-256 digest. This checks file integrity. Windows packages remain unsigned and macOS packages are ad hoc signed.

Windows Setup updates the per-user installation. Portable Windows users can install alongside their current folder. On macOS and Linux, finish the upgrade with the verified package in Downloads. Before installation, the app saves a private JSON backup under Update backups. Restore a backup from Study → Restore backup.

Uninstall opens the Windows uninstaller. For portable copies, macOS and Linux, follow the removal instructions for that package. Both choices leave local data in place. Uninstall with archive first writes a separate library backup. Choose a new filename outside the program folder. The file contains personal notes, work, grades, active and archived courses and their PDFs. It does not include preferences, draft courses, history or sign-ins. Save it somewhere private. Sign out of embedded websites before giving away a device.
