using System.Runtime.InteropServices;

namespace LiftoffAutoReset;

static class ResetTrigger
{
    // Virtual-key code for "R"
    private const byte VK_R = 0x52;
    private const uint KEYEVENTF_KEYUP = 0x0002;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern void keybd_event(
        byte bVk,
        byte bScan,
        uint dwFlags,
        nuint dwExtraInfo);

    public static void PressR()
    {
        keybd_event(VK_R, 0, 0, 0);              // key down
        Thread.Sleep(20);                          // brief hold so the game registers it
        keybd_event(VK_R, 0, KEYEVENTF_KEYUP, 0); // key up
    }
}
