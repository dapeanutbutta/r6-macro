using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace norecoil
{
    public class MouseMover
    {
        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, int dwExtraInfo);

        private const uint MOUSEEVENTF_MOVE = 0x0001;

        public void MoveMouseWithForce(int downForce, int leftForce, int rightForce)
        {
            int horizontal = rightForce - leftForce;
            mouse_event(MOUSEEVENTF_MOVE, horizontal, downForce, 0, 0);
            Thread.Sleep(1);
        }
    }
}