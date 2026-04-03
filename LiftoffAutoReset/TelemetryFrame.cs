namespace LiftoffAutoReset;

record Vec3(float X, float Y, float Z);

record Quat(float X, float Y, float Z, float W);

record ControlInput(float Throttle, float Yaw, float Pitch, float Roll);

record TelemetryFrame(
    float        Timestamp,
    Vec3         Velocity,
    Vec3         Gyro,
    float[]      MotorRPM,
    ControlInput Input,
    Quat         Attitude
);
