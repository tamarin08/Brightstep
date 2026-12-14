# Brightstep

A portable offline self-study app for Windows 10/11 with .NET Framework 4.8. Run Brightstep.exe or build from source with .\build.ps1 in PowerShell. Run .\Brightstep.exe --test preview.png to exercise a temporary library and render the dashboard.

![Today](preview.png)

Choose start for a single lesson. Notes save while you type. Use the circles beside lessons to complete or reopen them. Click a lesson to jump to it. The algebra course is a removable example.

## Course exchange

Choose import / AI, copy the prompt into ChatGPT, Dot or another assistant, then paste the result or load a UTF-8 JSON file. Review and save. Agents can write files directly in this format. Each lesson needs a title. Minutes default to 10 and must be between 1 and 1440.

```json
{"title":"Drawing","lessons":[{"unit":"Shape","title":"Draw a cup","minutes":5,"instructions":"Draw the outline without lifting the pencil. Compare the width and height to the original.","url":""}]}
```

Only HTTP and HTTPS links open in the default browser. Check destinations first. Online resources need connectivity. Completion is manual. Export one course at a time with or without notes and progress. Personal data lives in %LOCALAPPDATA%\Brightstep\library.json with the previous save in library.json.bak. Close the app before restoring a backup.

Remind me uses the installed Foul Imp agent when add_task is enabled. Choose a date and click add to send a one-time task, or copy the text. No automatic sync.
See [AGENTS.md](AGENTS.md) for the local JSON command interface, schema and teaching workflow. Build produces both Brightstep.exe and bright.exe. The outline shows completion and optional scores together.
