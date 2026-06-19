# Discord RPC System Monitor

A lightweight Windows console application that shows your real-time CPU and RAM usage as a custom Discord Rich Presence status.

![Status](https://img.shields.io/badge/platform-Windows-blue)
![Language](https://img.shields.io/badge/language-C%23-purple)

## Features

- 🖥️ Live CPU usage tracking
- 🧠 RAM usage display (used / total, in GB)
- 🔌 Custom Discord Application ID, saved locally after first run
- 🔄 Auto-updates every ~2.5 seconds
- ⚙️ Simple console-based first-time setup

## Preview

```
Details: CPU: 23%
State:   RAM: 11GB / 32GB
```

## Requirements

- Windows (uses `System.Diagnostics.PerformanceCounter`, which is Windows-only)
- A Discord Application with its own Client ID → create one at the [Discord Developer Portal](https://discord.com/developers/applications)
- Discord desktop client running in the background

## Setup

### Option 1: Download the release (recommended)

The app is published as a **self-contained build**, so you don't need the .NET runtime installed.

1. Grab the latest `.exe` from the [Releases](../../releases) page.
2. Run it.
3. On first launch, you'll be prompted for your Discord Application **Client ID**. This is saved to `id.txt` (next to the exe) so you only have to enter it once.
4. Make sure Discord is open — your status should update within a few seconds.

### Option 2: Build from source

1. Clone the repository:
   ```bash
   git clone https://github.com/Reak-ps/Discord-Live-Pc-RPC.git
   cd Discord-Live-Pc-RPC
   ```
2. Restore dependencies:
   ```bash
   dotnet restore
   ```
3. Run the app:
   ```bash
   dotnet run
   ```
4. Same first-launch flow as above (Client ID prompt → saved to `id.txt`).

Requires the .NET SDK only if building from source — not needed for the release exe.

## How it works

1. On startup, the app reads the Client ID from `id.txt`, or asks for it if the file doesn't exist yet.
2. A `DiscordRpcClient` connection is initialized using that ID.
3. The app then enters a loop where it:
   - Reads current CPU usage via `PerformanceCounter`
   - Calculates used/total RAM in GB
   - Pushes both values to Discord as the `Details` and `State` fields of your Rich Presence
   - Waits 2.5 seconds, then repeats

## Known Limitations

- **Windows only** — `PerformanceCounter` has no cross-platform equivalent
- `id.txt` stores your Client ID in **plain text** — make sure to add it to `.gitignore` so you don't accidentally commit it
- No graceful shutdown — the Discord RPC connection isn't explicitly disposed on exit
- The large image asset URL is currently hardcoded

## Suggested `.gitignore` entry

```
id.txt
```

## License

This project is licensed under the MIT License — see the [LICENSE](LICENSE) file for details.
