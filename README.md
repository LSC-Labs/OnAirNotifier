# OnAir Notifier (Windows Client)

A small Windows tray application that tells an **"On Air" light** in your network when your camera or microphone is in use. When you join a video call, the light outside your door goes on automatically. When the call ends, it goes off again.

## Download

| Package                                                                                                                                         | Contents                                                                                                           |
|-------------------------------------------------------------------------------------------------------------------------------------------------|--------------------------------------------------------------------------------------------------------------------|
| [OnAirNotifier-win-x64-standalone.zip](https://github.com/LSC-Labs/OnAirNotifier/releases/latest/download/OnAirNotifier-win-x64-standalone.zip) | Standalone: includes the .NET runtime. Unzip and start `OnAirNotifier.exe`.                                        |
| [OnAirNotifier-win-x64.zip](https://github.com/LSC-Labs/OnAirNotifier/releases/latest/download/OnAirNotifier-win-x64.zip)                       | Program files only. Requires the [.NET 10 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0). |

All versions are listed on the [releases page](https://github.com/LSC-Labs/OnAirNotifier/releases).

### Signature and Windows SmartScreen

The program files (`OnAirNotifier.exe`, `OnAirNotifier.dll`, `PLibNetCore.dll` and the language packs) are signed with a code signing certificate issued by the LSC Labs certificate authority:

```text
LSC-CA (root)  →  LSC-Labs (intermediate CA)  →  LSC-Labs (code signing)
```

The LSC Labs CA is a private CA. Windows does not know it out of the box. Two separate mechanisms are involved:

#### 1. Trusting the signature (LSC-CA root certificate)

Without the root certificate, Windows treats the signature as untrusted. *File properties → Digital Signatures* reports that the certificate chain ends in an untrusted root, and security prompts show **Unknown publisher**.

To make the signature valid, install the **LSC-CA root certificate** from [github.com/LSC-Labs/Root-Certificates](https://github.com/LSC-Labs/Root-Certificates):

- Download: [`LSC_(Root)_CA.crt`](https://github.com/LSC-Labs/Root-Certificates/raw/main/LSC_(Root)_CA.crt)
- First compare its SHA-256 fingerprint with the value published in that repository:
  `E6:DF:59:ED:77:3F:7B:E1:B8:C6:50:81:BC:EE:A9:BE:4C:04:BE:D6:9C:6C:B2:61:78:C7:9B:8C:10:23:E4:8A`
- Then import it into *Local Computer → Trusted Root Certification Authorities*. The repository's README has step-by-step instructions.

Only the root certificate is needed. The intermediate CA is embedded in the signature. Install the root only if you trust LSC Labs: Windows will then trust every certificate this CA issues.

After that, the signature is shown as valid and prompts name **LSC-Labs** as the publisher.

#### 2. SmartScreen (reputation)

Microsoft Defender SmartScreen is a separate check and **does not depend on the installed root certificate**. It checks files that come from the internet, that is, files carrying the "Mark of the Web". Files extracted from a downloaded zip with Windows Explorer inherit this mark. SmartScreen decides based on *reputation*: how often Microsoft has seen this file or signing certificate without problems.

A new release, signed with a certificate Microsoft does not know, has no reputation. On the first start, Windows therefore usually shows:

> **Windows protected your PC** – Microsoft Defender SmartScreen prevented an unrecognized app from starting.

To start the app anyway:

- Click **More info**, check the publisher and file name, then click **Run anyway**. This is needed once per file.
- Or remove the mark before unzipping: right-click the downloaded zip → *Properties* → check **Unblock** → *OK*, then extract it. In PowerShell: `Unblock-File .\OnAirNotifier-win-x64.zip`.

Notes:

- On Windows 11 with **Smart App Control** enabled, apps without reputation and without a signature from a publicly trusted CA can be blocked completely, without a "Run anyway" option.
- In managed environments, administrators can distribute the root certificate and SmartScreen settings through Group Policy or Intune.
- Only a code signing certificate from a publicly trusted CA (or a service such as Azure Trusted Signing) can build reputation with Microsoft over time. Even then, new certificates usually start with SmartScreen warnings.

## Objectives

- **Detect local media usage automatically.** No manual switching: the app notices when any application on the PC starts using the webcam or the microphone.
- **Signal the status to an On Air light.** The light is a network device (the ESP-based [OnAir Light](https://github.com/LSC-Labs/OnAir-Light)) that is controlled through a simple HTTP/REST interface.
- **Stay out of the way.** The app runs in the system tray, can start with Windows logon, and shows the current state through its tray icon.
- **Support several PCs per light.** The light keeps track of each client separately. It stays on while at least one PC reports active media.

## Hardware: OnAir Light

The matching hardware is the **OnAir Light** at [github.com/LSC-Labs/OnAir-Light](https://github.com/LSC-Labs/OnAir-Light). It is open-source (MIT) firmware for a Wemos D1 mini (ESP8266). The firmware supports:

- REST API and MQTT, for smart-home integration
- several clients at the same time, and several networked lights
- RF433 remote controls, a button, LED strips up to 50 W and an optional battery/UPS
- a web admin interface, OTA firmware updates and config backup/restore

Build or flash the light as described in that repository. Then enter its address in this app's settings (default `http://onairlight`).

## How it works

1. **Detection.** Windows records camera and microphone access per application in the registry under
   `HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\{webcam|microphone}`.
   The app watches these keys through WMI (`RegistryTreeChangeEvent`). A device counts as "in use" while an application has an open usage entry. See `Controls/CMediaNodeWatcher.cs`.
2. **Notification.** When the state changes, the app calls the light's REST endpoints. See `Controls/COnAirDevice.cs` and `Models/DeviceRequest.cs`:

   | Endpoint     | Meaning                                                  |
   |--------------|----------------------------------------------------------|
   | `/audio/on`  | Microphone in use                                        |
   | `/audio/off` | Microphone no longer in use                              |
   | `/video/on`  | Camera in use                                            |
   | `/video/off` | Camera no longer in use                                  |
   | `/media/off` | Camera and microphone off for this client (sent on exit) |
   | `/status`    | Device status as JSON (Wi-Fi, clients, on-air state)     |

   The light identifies each client by its IP address, so the on/off calls only change this PC's entry.

3. **Status and resync.** The app polls `/status` about every 10 seconds to show the light's state. It also re-sends its own state every 10 minutes, so the light recovers after a reboot.
4. **Exit.** When the app is closed (including Windows logoff/shutdown), it sends `/media/off` so this PC no longer keeps the light on.
5. **Update check.** On startup, the app asks GitHub for the latest release (`api.github.com/repos/LSC-Labs/OnAirNotifier/releases/latest`). If it is newer than the installed version, a Windows notification appears; clicking it opens the download page. Errors, such as no internet connection, are only logged.
   This check is **off for ClickOnce installations** (publish profiles with web download link), because ClickOnce updates the app itself. The app detects this by the `ClickOnce_IsNetworkDeployed` environment variable of the ClickOnce launcher, or by running from the ClickOnce cache (`%LOCALAPPDATA%\Apps\2.0`), for example when started by the autostart entry. In that case the update options in the settings are disabled.
   For ClickOnce installations, the autostart entry points to the start menu shortcut (`.appref-ms`) instead of the `.exe` in the ClickOnce cache, so ClickOnce also checks for updates when the app starts with Windows.

### Languages

The user interface is available in **English, German, Italian, Spanish and French**. By default the app uses the Windows display language; other languages fall back to English. The language can be changed in the settings and is applied immediately.

The texts are in `Properties/Strings.resx` (English) and `Properties/Strings.<lang>.resx` (`de`, `it`, `es`, `fr`). To add a language, add a `Strings.<lang>.resx` with the same keys and add the code to `Localization.SupportedLanguages` and `SatelliteResourceLanguages` in the project file.

### Settings

You can change these in the settings dialog of the app:

| Setting                           | Default             | Description                                                                            |
|-----------------------------------|---------------------|----------------------------------------------------------------------------------------|
| On Air light URL                  | `http://onairlight` | Base URL of the On Air light                                                           |
| Always on top                     | off                 | Keep the main window above other windows                                               |
| Minimize to tray                  | off                 | Start minimized in the system tray                                                     |
| Start with logon                  | on                  | Registers the app under `HKCU\...\Run` (ClickOnce: its start menu shortcut)            |
| Language                          | system default      | User interface language                                                                |
| Check for new versions on startup | on                  | Shows a notification when a new release is available (not for ClickOnce installations) |
| *Check now* (button)              | –                   | Checks immediately and shows the result in the dialog                                  |

Command line options are defined in `Arguments.xml`. One example is `LogFile:<path>`, which writes a log file.

## Repository layout

```
OnAirNotifier.sln / .csproj   WinForms application (.NET 10 LTS, Windows only)
Controls/                     Media watchers (camera/microphone), REST client for the light, update check
Models/                       Request/response and device status models
Data/                         Settings, localization and application messages
Forms/                        Settings and About dialogs
Resources/                    Icons and images
Properties/Strings*.resx      UI texts (en, de, it, es, fr)
Properties/PublishProfiles/   ClickOnce publish profiles
libs/PLibNetCoreV4/           Git submodule: PLibNetCore library (application runtime, config, logging, arguments, message bus)
```

## Building

### Prerequisites

- **.NET 10 SDK** or newer
- **Windows 10/11** to run the app. Building on macOS or Linux also works, see below.
- Optional: **Visual Studio 2026** (workload ".NET desktop development") for the designer and ClickOnce publishing
- Access to the library repository `https://git.liebl-online.ddnss.de/lsc-labs/PLibNetCoreV4.git`

### 1. Clone including the submodule

```bash
git clone --recurse-submodules <repository-url> OnAirNotifier
```

If you already cloned without submodules, run:

```bash
git submodule update --init --recursive
```

To update the library to the newest version later:

```bash
git submodule update --remote libs/PLibNetCoreV4
git add libs/PLibNetCoreV4 && git commit -m "Update PLibNetCoreV4"
```

### 2. Build

**Visual Studio:** open `OnAirNotifier.sln`, then build with `Ctrl+Shift+B`.

**Command line (Windows):**

```bash
dotnet build OnAirNotifier.sln -c Release
```

**Command line (macOS/Linux, compile check only, the app does not run there):**

```bash
dotnet build OnAirNotifier.sln -c Release -p:EnableWindowsTargeting=true
```

The output is written to `bin/<Configuration>/net10.0-windows/OnAirNotifier.exe`.

> Debug builds write a log to `C:\temp\OnAirNotifier.log`.

### 3. Release packages (GitHub Actions)

The workflow [.github/workflows/release.yml](.github/workflows/release.yml) builds two zip files on Windows:

| File                                   | Contents                                              |
|----------------------------------------|-------------------------------------------------------|
| `OnAirNotifier-win-x64-standalone.zip` | Self-contained, includes the .NET runtime             |
| `OnAirNotifier-win-x64.zip`            | Framework-dependent, needs the .NET 10 Desktop Runtime |

To create a release, push a version tag. The tag sets the program version:

```bash
git tag v1.0.7
git push origin v1.0.7
```

The workflow attaches both files to a GitHub release. The links under [Download](#download) always point to the latest release. A manual run (*Actions → Build release packages → Run workflow*) only builds the zip files as workflow artifacts and does not create a release.

#### Code signing in the workflow

The workflow signs `OnAirNotifier.exe`, `OnAirNotifier.dll`, `PLibNetCore.dll` and the language packs `<lang>/OnAirNotifier.resources.dll` (with an SHA-256 signature and a timestamp) using the certificate stored in two repository secrets (*Settings → Secrets and variables → Actions*):

| Secret                   | Value                                                 |
|--------------------------|-------------------------------------------------------|
| `CODE_SIGN_PFX_BASE64`   | The `.pfx` file, base64 encoded                       |
| `CODE_SIGN_PFX_PASSWORD` | The `.pfx` password (only needed if the file has one) |

Create the base64 value with `base64 -i "LSC-Labs_(Code_Sign).pfx" | pbcopy` (macOS) or `[Convert]::ToBase64String([IO.File]::ReadAllBytes("LSC-Labs_(Code_Sign).pfx")) | Set-Clipboard` (PowerShell). If `CODE_SIGN_PFX_BASE64` is not set, the packages are built unsigned and the run shows a warning.

To build the same packages locally (on Windows; on macOS/Linux add `-p:EnableWindowsTargeting=true`):

```bash
dotnet publish OnAirNotifier.csproj -c Release -r win-x64 --self-contained true  -p:DebugType=none -o out/standalone
dotnet publish OnAirNotifier.csproj -c Release -r win-x64 --self-contained false -p:DebugType=none -o out/runtime
```

### 4. Publish (ClickOnce)

There are three publish profiles in `Properties/PublishProfiles/`:

| Profile             | Runtime                      | Description                         |
|---------------------|------------------------------|-------------------------------------|
| `ClickOnceProfile`  | framework-dependent, any CPU | ClickOnce install with auto-update  |
| `DotNet-Runtime`    | framework-dependent, win-x64 | Requires the .NET 10 Desktop Runtime |
| `DotNet-Standalone` | self-contained, win-x64      | Includes the .NET runtime           |

Publish from Visual Studio: right-click the project, choose **Publish**, then select the profile.

#### Code signing key

The ClickOnce manifests are signed with `LSC-Labs_(Code_Sign).pfx`. **This key is not part of the repository, on purpose.** `.gitignore` excludes `*.pfx`, `*.p12`, `*.snk` and similar files.

To publish signed builds, copy the key file into the project root next to `OnAirNotifier.csproj`, using exactly that file name. You can also select your own certificate under *Project properties → Publish → Signing*. Never commit key files.

## License

(c) 2024 LSC Labs – P. Liebl
