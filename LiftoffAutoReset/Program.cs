using LiftoffAutoReset;

Console.WriteLine("=== Liftoff Auto-Reset Plugin ===");
Console.WriteLine($"Listening on UDP port {Config.Port}");
Console.WriteLine($"Gyro threshold : {Config.GyroThreshold} deg/s");
Console.WriteLine($"Motor stall RPM: {Config.MotorStallRPM}");
Console.WriteLine($"Velocity impulse: {Config.VelocityImpulse} m/s");
Console.WriteLine($"Cooldown       : {Config.CooldownSeconds}s");
Console.WriteLine();
// Verify TelemetryConfiguration.json is in place
var localAppDataLow = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AppData", "LocalLow");
var telemetryConfigPath = Path.Combine(localAppDataLow, "LuGus Studios", "Liftoff", "TelemetryConfiguration.json");

if (!File.Exists(telemetryConfigPath))
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("[SETUP REQUIRED] TelemetryConfiguration.json not found.");
    Console.WriteLine($"Copy the included TelemetryConfiguration.json to:");
    Console.WriteLine($"  {telemetryConfigPath}");
    Console.ResetColor();
    Console.WriteLine();
}
else
{
    Console.WriteLine($"[OK] TelemetryConfiguration.json found at:");
    Console.WriteLine($"     {telemetryConfigPath}");
    Console.WriteLine();
}

Console.WriteLine("Make sure Liftoff is running with telemetry enabled.");
Console.WriteLine("Press Ctrl+C to stop.");
Console.WriteLine();

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

using var listener = new TelemetryListener(Config.Port);
var detector = new CrashDetector();

TelemetryFrame? previous = null;
int frameCount = 0;

try
{
    await foreach (var frame in listener.ReadFramesAsync(cts.Token))
    {
        frameCount++;

        if (frameCount % 300 == 0) // heartbeat every ~5s at 60Hz
            Console.WriteLine($"[OK] Receiving telemetry — frame #{frameCount}");

        if (detector.Analyze(frame, previous))
        {
            Console.WriteLine("[ACTION] Pressing R to reset run...");
            ResetTrigger.PressR();
        }

        previous = frame;
    }
}
catch (OperationCanceledException)
{
    // Normal shutdown via Ctrl+C
}

Console.WriteLine("Stopped.");
