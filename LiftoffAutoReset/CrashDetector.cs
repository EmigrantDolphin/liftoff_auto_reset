namespace LiftoffAutoReset;

class CrashDetector
{
    private DateTime _lastReset = DateTime.MinValue;

    // Returns true when a crash is detected AND the cooldown has elapsed.
    // Pass the current and previous frames; previous may be null on the first call.
    public bool Analyze(TelemetryFrame current, TelemetryFrame? previous)
    {
        if (InCooldown())
            return false;

        if (IsGyroSpike(current))
        {
            Console.WriteLine($"[CRASH] Gyro spike detected: " +
                $"X={current.Gyro.X:F0} Y={current.Gyro.Y:F0} Z={current.Gyro.Z:F0} deg/s");
            RecordReset();
            return true;
        }

        if (IsMotorStall(current))
        {
            Console.WriteLine($"[CRASH] Motor stall detected while throttle={current.Input.Throttle:F2}");
            RecordReset();
            return true;
        }

        if (previous is not null && IsVelocityImpact(current, previous))
        {
            float prevSpeed = Speed(previous.Velocity);
            float currSpeed = Speed(current.Velocity);
            Console.WriteLine($"[CRASH] Velocity impulse: {prevSpeed:F1} -> {currSpeed:F1} m/s");
            RecordReset();
            return true;
        }

        return false;
    }

    private bool InCooldown() =>
        (DateTime.UtcNow - _lastReset).TotalSeconds < Config.CooldownSeconds;

    private void RecordReset() => _lastReset = DateTime.UtcNow;

    private static bool IsGyroSpike(TelemetryFrame f) =>
        MathF.Abs(f.Gyro.X) > Config.GyroThreshold ||
        MathF.Abs(f.Gyro.Y) > Config.GyroThreshold ||
        MathF.Abs(f.Gyro.Z) > Config.GyroThreshold;

    private static bool IsMotorStall(TelemetryFrame f)
    {
        if (f.Input.Throttle <= Config.ThrottleDeadzone)
            return false;

        if (f.MotorRPM is null || f.MotorRPM.Length == 0)
            return false;

        return f.MotorRPM.All(rpm => rpm < Config.MotorStallRPM);
    }

    private static bool IsVelocityImpact(TelemetryFrame current, TelemetryFrame previous)
    {
        float delta = MathF.Abs(Speed(current.Velocity) - Speed(previous.Velocity));
        return delta > Config.VelocityImpulse;
    }

    private static float Speed(Vec3 v) =>
        MathF.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);
}
