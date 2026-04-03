using System.Net;
using System.Net.Sockets;

namespace LiftoffAutoReset;

class TelemetryListener : IDisposable
{
    private readonly UdpClient _udp;

    public TelemetryListener(int port)
    {
        _udp = new UdpClient(port);
    }

    public async IAsyncEnumerable<TelemetryFrame> ReadFramesAsync(
        CancellationToken ct = default)
    {
        while (!ct.IsCancellationRequested)
        {
            UdpReceiveResult result;
            try
            {
                result = await _udp.ReceiveAsync(ct);
            }
            catch (OperationCanceledException)
            {
                yield break;
            }

            TelemetryFrame? frame;
            try
            {
                using var ms = new MemoryStream(result.Buffer);
                using var br = new BinaryReader(ms);

                float timestamp = br.ReadSingle();
                var velocity    = new Vec3(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
                var gyro        = new Vec3(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
                byte motorCount = br.ReadByte();
                var motorRPM    = new float[motorCount];
                for (int i = 0; i < motorCount; i++) motorRPM[i] = br.ReadSingle();
                var input       = new ControlInput(br.ReadSingle(), br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
                var attitude    = new Quat(br.ReadSingle(), br.ReadSingle(), br.ReadSingle(), br.ReadSingle());

                frame = new TelemetryFrame(timestamp, velocity, gyro, motorRPM, input, attitude);
            }
            catch (Exception)
            {
                // Malformed or short packet — skip it
                continue;
            }

            yield return frame;
        }
    }

    public void Dispose() => _udp.Dispose();
}
