# Liftoff Auto-Reset Plugin

Automatically resets your run when your drone crashes, without pressing R manually.

## Requirements

- Windows
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Liftoff installed via Steam (version 1.5.12 or later)

---

## Setup

### Step 1 — Place the telemetry config

Copy `LiftoffAutoReset/TelemetryConfiguration.json` to:

```
%LOCALAPPDATA%Low\LuGus Studios\Liftoff\
```

Paste that path directly into the Windows Run dialog (`Win + R`) to open the folder. Create it if it doesn't exist.

The file tells Liftoff to stream drone data to the plugin over UDP on port 9001. There is no in-game toggle — the config file is all that's needed.

### Step 2 — Run the plugin

```bash
cd LiftoffAutoReset
dotnet run
```

The plugin will warn if it can't find the config file in place.

### Step 3 — Load a track in Liftoff and fly

Liftoff starts streaming telemetry once the drone spawns. If the plugin isn't picking up data after loading a track, press **R** once in-game to force a respawn and trigger the stream.

When you crash, the plugin detects it and presses **R** automatically.

---

## Tuning crash sensitivity

Edit thresholds in `Config.cs`, then `dotnet build`:

| Setting | Default | Adjust if... |
|---|---|---|
| `GyroThreshold` | 800 °/s | Too sensitive on sharp turns → raise it. Missing crashes → lower it. |
| `VelocityImpulse` | 15 m/s | Triggering on hard braking → raise it. |
| `CooldownSeconds` | 2.0 s | Resets fire twice in a row → raise it. |
