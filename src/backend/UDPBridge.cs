using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace FNFOverlayBackend
{
    public class UDPBridge : IDisposable
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        private readonly long[] releaseTicks = new long[6];
        private readonly object stateLock = new object();
        private bool isRunning = false;
        private Thread watcherThread;
        private string lastProcessedStamp = "";

        public void Start(int port = 45678)
        {
            if (isRunning) return;
            isRunning = true;
            watcherThread = new Thread(WatchLoop);
            watcherThread.IsBackground = true;
            watcherThread.Start();
        }

        private void WatchLoop()
        {
            StringBuilder titleBuilder = new StringBuilder(256);
            // "60.4 FPS | 140095 MB" formatini yakalar
            Regex sigRegex = new Regex(@"60\.([0-5]) FPS \| (\d+)-(\d+) MB", RegexOptions.Compiled);

            while (isRunning)
            {
                try
                {
                    IntPtr hwnd = GetForegroundWindow();
                    if (hwnd != IntPtr.Zero)
                    {
                        titleBuilder.Clear();
                        if (GetWindowText(hwnd, titleBuilder, titleBuilder.Capacity) > 0)
                        {
                            Match match = sigRegex.Match(titleBuilder.ToString());
                            if (match.Success)
                            {
                                string stamp = match.Groups[1].Value + "_" + match.Groups[2].Value + "_" + match.Groups[3].Value;
                                if (stamp != lastProcessedStamp)
                                {
                                    lastProcessedStamp = stamp;
                                    int idx = int.Parse(match.Groups[1].Value);
                                    int dur = int.Parse(match.Groups[3].Value);

                                    if (idx >= 0 && idx < releaseTicks.Length && dur > 0)
                                    {
                                        long targetRelease = Environment.TickCount + dur;
                                        lock (stateLock)
                                        {
                                            if (targetRelease > releaseTicks[idx])
                                                releaseTicks[idx] = targetRelease;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch { }
                Thread.Sleep(4);
            }
        }

        public bool IsKeyActive(int keyIndex)
        {
            if (!isRunning || keyIndex < 0 || keyIndex >= releaseTicks.Length) return false;
            lock (stateLock) { return Environment.TickCount < releaseTicks[keyIndex]; }
        }

        public void Dispose()
        {
            isRunning = false;
        }
    }
}
