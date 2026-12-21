# Codex Switch Plus

[中文版](README.md) · [Security](SECURITY.md) · [MIT](LICENSE)

A Windows desktop account switcher and quota viewer for Codex. This independent fork of [Gerson369/chatgpt-codex-switch](https://github.com/Gerson369/chatgpt-codex-switch) is not affiliated with OpenAI.

![Preview with fictional accounts](docs/en.png)

The Plus edition adds a DPI-aware single-column layout, Pro Lite labels, search by plan, and a low-quota count after refresh. Right-click a row to copy remaining percentages and reset times without email addresses or workspace IDs. Missing windows are not counted as zero. Workspace labels are inferred from plan names.

## Run on Windows

Use Windows 10/11 x64, .NET Framework 4.8 and the Microsoft Store Codex desktop app with file-based ChatGPT login. Run ` .\build.ps1 ` from the repository root in PowerShell to compile and test. Use `dist\CodexSwitchPlus.exe --preview` for fictional accounts or omit the flag for normal use.

The first launch saves your current login locally with Windows DPAPI. Add other accounts via Codex login. **Finish tasks and save work first.** Switching terminates matching Codex processes and restarts the desktop app. Verify the new account before confirming, or restore the previous login. Local chat and project data are shared, not isolated. The original app and this fork share the same vault.

## Language

The first launch uses Simplified Chinese on Chinese-language systems and English elsewhere. Click **English** or **简体中文** in the title bar once any active operation finishes. This reopens the switcher and refreshes quotas without restarting Codex. The preference is saved separately in `%LOCALAPPDATA%\CodexLocalSwitcher\language.txt`. Notes and external sign-in windows retain their own language.

Try `--preview --zh` or `--preview --en` without changing your saved preference.

 The app does not rotate accounts or resume interrupted tasks automatically.
