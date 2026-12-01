# OnAir Notifier (Windows Client)

A small Windows tray application that tells an **"On Air" light** in your network when your camera or microphone is in use. When you join a video call, the light outside your door goes on automatically. When the call ends, it goes off again.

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

### Settings

You can change these in the settings dialog of the app:

| Setting               | Default             | Description                                    |
|-----------------------|---------------------|------------------------------------------------|
| On Air light URL      | `http://onairlight` | Base URL of the On Air light                   |
| Always on top         | off                 | Keep the main window above other windows       |
| Minimize to tray      | off                 | Start minimized in the system tray             |
| Start with logon      | on                  | Registers the app under `HKCU\...\Run`         |

Command line options are defined in `Arguments.xml`. One example is `LogFile:<path>`, which writes a log file.

## Repository layout

```
OnAirNotifier.sln / .csproj   WinForms application (.NET 8, Windows only)
Controls/                     Media watchers (camera/microphone) and the REST client for the light
Models/                       Request/response and device status models
Data/                         Settings and application messages
Forms/                        Settings and About dialogs
Resources/                    Icons and images
Properties/PublishProfiles/   ClickOnce publish profiles
libs/PLibNetCoreV4/           Git submodule: PLibNetCore library (application runtime, config, logging, arguments, message bus)
```

## Building

### Prerequisites

- **.NET 8 SDK** or newer
- **Windows 10/11** to run the app. Building on macOS or Linux also works, see below.
- Optional: **Visual Studio 2022** (workload ".NET desktop development") for the designer and ClickOnce publishing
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

The output is written to `bin/<Configuration>/net8.0-windows/OnAirNotifier.exe`.

> Debug builds write a log to `C:\temp\OnAirNotifier.log`.

### 3. Publish (ClickOnce)

There are three publish profiles in `Properties/PublishProfiles/`:

| Profile             | Runtime                      | Description                              |
|---------------------|------------------------------|------------------------------------------|
| `ClickOnceProfile`  | framework-dependent, any CPU | ClickOnce install with auto-update       |
| `DotNet-Runtime`    | framework-dependent, win-x64 | Requires the .NET 8 Desktop Runtime      |
| `DotNet-Standalone` | self-contained, win-x64      | Includes the .NET runtime                |

Publish from Visual Studio: right-click the project, choose **Publish**, then select the profile.

#### Code signing key

The ClickOnce manifests are signed with `LSC-Labs_(Code_Sign).pfx`. **This key is not part of the repository, on purpose.** `.gitignore` excludes `*.pfx`, `*.p12`, `*.snk` and similar files.

To publish signed builds, copy the key file into the project root next to `OnAirNotifier.csproj`, using exactly that file name. You can also select your own certificate under *Project properties → Publish → Signing*. Never commit key files.

## License

(c) 2024 LSC Labs – P. Liebl
