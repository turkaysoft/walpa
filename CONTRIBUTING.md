# Contributing to Walpa

## Start here

| What you want to do | Where to go |
| --- | --- |
| **Report a bug or propose a concrete change** | [Open an issue](https://github.com/turkaysoft/walpa/issues/new/choose). Search for duplicates and link related discussions. |
| **Ask a question or share an early idea** | Use [Q&A](https://github.com/turkaysoft/walpa/discussions/categories/q-a) for troubleshooting and [Ideas](https://github.com/turkaysoft/walpa/discussions/categories/ideas) for feedback. |
| **Contribute a translation** | Follow the [translation guide](https://github.com/turkaysoft/walpa/discussions/1) for AI-assisted drafts. Review every translated entry before submitting. |
| **Report a vulnerability** | Follow the [security policy](SECURITY.md) and report it privately. |

## Title conventions

Use a concise English title with one prefix.

| Where | Prefixes |
| --- | --- |
| Issues and Discussions | `[Bug]`, `[Request]`, `[Question]`, `[Feedback]`, `[Announcement]`, `[Roadmap]`, `[Internal]` |
| Pull requests | `[Fix]`, `[Feature]`, `[Translation]`, `[Docs]`, `[Maintenance]` |

Reserve `[Internal]` for maintainer-owned work. For example: `[Bug] Incorrect driver count` or `[Fix] Correct the driver count`.

## Build and submit

Use Windows with Visual Studio or Visual Studio Build Tools, the .NET desktop development tools, and the .NET Framework 4.8.1 targeting pack. Open `Walpa/Walpa.slnx` in Visual Studio, or run these commands from a Visual Studio Developer Command Prompt in the repository root:

```bat
msbuild Walpa\Walpa.slnx /m /p:Configuration=Release /p:Platform=x64
msbuild Walpa\Walpa.slnx /m /p:Configuration=Release /p:Platform=ARM64
```

| Step | What to do |
| --- | --- |
| **Build** | Find the executables in `Walpa/bin/x64/Release/` and `Walpa/bin/ARM64/Release/`. Both use the tracked translations in `Walpa/bin/x64/Release/w_langs/`. |
| **Test** | Run the executable for your architecture and check the screens or features you changed. |
| **Submit** | Work on a branch and open a focused pull request against `main`. Say what you tested, on which platform, and what remains untested. |

Before sharing screenshots or diagnostic reports, check the contents and filenames for personal or device identifiers.

## Release checklist

| Check | What to verify |
| --- | --- |
| **Builds** | Build x64 and ARM64. Smoke-test each on matching Windows hardware where available. |
| **ZIP contents** | Include `Walpa_x64.exe` and `Walpa_arm64.exe` next to one shared `w_langs/` folder containing `English.ini`. |
| **Updater** | Check `TSUpdater.exe` separately before packaging. It is built outside this repository and is not covered by Walpa's build checks. |
| **Checksum** | Verify the final ZIP and record its SHA-256 in the release notes. Recheck the checksum whenever the uploaded ZIP is replaced. |
