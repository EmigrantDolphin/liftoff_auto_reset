# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run

```bash
cd LiftoffAutoReset
dotnet build
dotnet run
```

Requires: .NET 8 SDK, Windows (uses `user32.dll` P/Invoke).

## Architecture

This is a standalone .NET 8 console app that sits outside Liftoff and communicates with it via the game's built-in UDP telemetry API (added in Liftoff 1.5.12).

**Data flow:**
```
Liftoff (UDP :9001) → TelemetryListener → CrashDetector → ResetTrigger (keybd_event "R")
```

- **`TelemetryListener`** — binds a `UdpClient`, yields `TelemetryFrame` records via `IAsyncEnumerable`. Parses binary packets using `BinaryReader`; skips malformed/short packets silently.
- **`TelemetryFrame`** — C# record tree. Fields: `Timestamp`, `Velocity`, `Gyro`, `MotorRPM[]`, `Input` (throttle/yaw/pitch/roll), `Attitude` (quaternion).
- **`CrashDetector`** — stateful; compares current frame to previous. Fires on any of: gyro spike, all-motor stall with active throttle, or large frame-to-frame velocity delta. Enforces a cooldown after each trigger.
- **`ResetTrigger`** — calls `keybd_event` from `user32.dll` to synthesize an "R" keypress against the foreground window.
- **`Config`** — all detection thresholds as `const` values. Tune here first before touching logic.

## Telemetry Wire Format

Liftoff sends **binary packed floats** (little-endian IEEE 754), not JSON. Packet layout matches the `StreamFormat` array in the config file. For the current config:

| Field     | Layout                                      |
|-----------|---------------------------------------------|
| Timestamp | 1 float (4 bytes)                           |
| Velocity  | 3 floats: X, Y, Z                           |
| Gyro      | 3 floats: X, Y, Z                           |
| MotorRPM  | 1 byte (motor count) + count × 4-byte float |
| Input     | 4 floats: Throttle, Yaw, Pitch, Roll        |
| Attitude  | 4 floats: X, Y, Z, W (quaternion)           |

Total packet size for a quad: **77 bytes**.

## Telemetry Setup (user action required)

The plugin does not configure Liftoff. The user must place `TelemetryConfiguration.json` in:

```
%LOCALAPPDATA%Low\LuGus Studios\Liftoff\
```

File contents:
```json
{
  "EndPoint": "127.0.0.1:9001",
  "StreamFormat": ["Timestamp", "Velocity", "Gyro", "MotorRPM", "Input", "Attitude"]
}
```

Liftoff reads this file on each drone reset/spawn (not at game launch). If the JSON is malformed, Liftoff shows a popup after the next reset.

## Tuning Crash Detection

All thresholds live in `Config.cs`:

| Constant | Default | Effect |
|---|---|---|
| `GyroThreshold` | 800 °/s | Lower → more sensitive to impacts |
| `MotorStallRPM` | 100 | RPM floor for "stalled" motor |
| `ThrottleDeadzone` | 0.1 | Ignore stall check below this throttle |
| `VelocityImpulse` | 15 m/s | Frame-to-frame speed drop for impact |
| `CooldownSeconds` | 2.0 s | Minimum time between resets |
