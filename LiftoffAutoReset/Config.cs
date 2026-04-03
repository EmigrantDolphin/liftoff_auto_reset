namespace LiftoffAutoReset;

static class Config
{
    // UDP port that matches TelemetryConfiguration.json
    public const int Port = 9001;

    // Gyro spike threshold in degrees/second (any single axis)
    // Lower = more sensitive. Raise if sharp turns trigger false resets.
    public const float GyroThreshold = 800f;

    // Motor RPM below which a motor is considered stalled
    public const float MotorStallRPM = 100f;

    // Throttle above this value is considered "active"
    public const float ThrottleDeadzone = 0.1f;

    // Frame-to-frame speed change (m/s) that indicates a violent impact
    public const float VelocityImpulse = 15f;

    // Seconds to wait after a reset before allowing another one
    public const double CooldownSeconds = 2.0;
}
