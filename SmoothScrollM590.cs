using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace SmoothScrollM590
{
    internal sealed class SmoothConfig
    {
        public string Preset = "Trackpad";
        public bool Enabled = true;
        public bool SmoothHorizontal = true;
        public int TargetHz = 120;
        public double BaseSpeed = 0.55;
        public double FlickGain = 3.4;
        public double SlowFriction = 13.5;
        public double FlickFriction = 4.2;
        public double AttackRate = 32.0;
        public double StopVelocity = 12.0;
        public string ExcludedProcesses = string.Empty;

        public SmoothConfig Clone()
        {
            SmoothConfig copy = new SmoothConfig();
            copy.Preset = Preset;
            copy.Enabled = Enabled;
            copy.SmoothHorizontal = SmoothHorizontal;
            copy.TargetHz = TargetHz;
            copy.BaseSpeed = BaseSpeed;
            copy.FlickGain = FlickGain;
            copy.SlowFriction = SlowFriction;
            copy.FlickFriction = FlickFriction;
            copy.AttackRate = AttackRate;
            copy.StopVelocity = StopVelocity;
            copy.ExcludedProcesses = ExcludedProcesses;
            return copy;
        }

        public void ApplyPreset(string presetName)
        {
            if (string.Equals(presetName, "Snappy", StringComparison.OrdinalIgnoreCase))
            {
                Preset = "Snappy";
                BaseSpeed = 0.65;
                FlickGain = 2.5;
                SlowFriction = 16.5;
                FlickFriction = 6.5;
                AttackRate = 45.0;
                StopVelocity = 14.0;
            }
            else if (string.Equals(presetName, "Silky", StringComparison.OrdinalIgnoreCase))
            {
                Preset = "Silky";
                BaseSpeed = 0.60;
                FlickGain = 4.2;
                SlowFriction = 10.0;
                FlickFriction = 2.8;
                AttackRate = 26.0;
                StopVelocity = 8.0;
            }
            else
            {
                Preset = "Trackpad";
                BaseSpeed = 0.55;
                FlickGain = 3.4;
                SlowFriction = 13.5;
                FlickFriction = 4.2;
                AttackRate = 32.0;
                StopVelocity = 12.0;
            }
        }

        public HashSet<string> BuildExcludedSet()
        {
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrEmpty(ExcludedProcesses))
            {
                return set;
            }

            string[] parts = ExcludedProcesses.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                string name = parts[i].Trim();
                if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                {
                    name = name.Substring(0, name.Length - 4);
                }
                if (name.Length > 0)
                {
                    set.Add(name);
                }
            }
            return set;
        }

        public void Clamp()
        {
            if (TargetHz < 30) TargetHz = 30;
            if (TargetHz > 240) TargetHz = 240;
            if (BaseSpeed < 0.15) BaseSpeed = 0.15;
            if (BaseSpeed > 3.0) BaseSpeed = 3.0;
            if (FlickGain < 0.0) FlickGain = 0.0;
            if (FlickGain > 10.0) FlickGain = 10.0;
            if (SlowFriction < 3.0) SlowFriction = 3.0;
            if (SlowFriction > 30.0) SlowFriction = 30.0;
            if (FlickFriction < 0.8) FlickFriction = 0.8;
            if (FlickFriction > 15.0) FlickFriction = 15.0;
            if (FlickFriction > SlowFriction) FlickFriction = SlowFriction;
            if (AttackRate < 8.0) AttackRate = 8.0;
            if (AttackRate > 120.0) AttackRate = 120.0;
            if (StopVelocity < 1.0) StopVelocity = 1.0;
            if (StopVelocity > 40.0) StopVelocity = 40.0;
            if (Preset == null) Preset = "Trackpad";
            if (ExcludedProcesses == null) ExcludedProcesses = string.Empty;
        }

        public static SmoothConfig Parse(string[] lines)
        {
            SmoothConfig cfg = new SmoothConfig();
            if (lines == null)
            {
                return cfg;
            }

            CultureInfo inv = CultureInfo.InvariantCulture;
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line == null) continue;
                line = line.Trim();
                if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";")) continue;

                int eq = line.IndexOf('=');
                if (eq <= 0) continue;

                string key = line.Substring(0, eq).Trim();
                string val = line.Substring(eq + 1).Trim();

                bool b;
                int iv;
                double dv;

                if (string.Equals(key, "Preset", StringComparison.OrdinalIgnoreCase))
                {
                    if (val.Length > 0) cfg.Preset = val;
                }
                else if (string.Equals(key, "Enabled", StringComparison.OrdinalIgnoreCase))
                {
                    if (bool.TryParse(val, out b)) cfg.Enabled = b;
                }
                else if (string.Equals(key, "SmoothHorizontal", StringComparison.OrdinalIgnoreCase))
                {
                    if (bool.TryParse(val, out b)) cfg.SmoothHorizontal = b;
                }
                else if (string.Equals(key, "TargetHz", StringComparison.OrdinalIgnoreCase))
                {
                    if (int.TryParse(val, NumberStyles.Integer, inv, out iv)) cfg.TargetHz = iv;
                }
                else if (string.Equals(key, "BaseSpeed", StringComparison.OrdinalIgnoreCase))
                {
                    if (double.TryParse(val, NumberStyles.Float, inv, out dv)) cfg.BaseSpeed = dv;
                }
                else if (string.Equals(key, "FlickGain", StringComparison.OrdinalIgnoreCase))
                {
                    if (double.TryParse(val, NumberStyles.Float, inv, out dv)) cfg.FlickGain = dv;
                }
                else if (string.Equals(key, "SlowFriction", StringComparison.OrdinalIgnoreCase))
                {
                    if (double.TryParse(val, NumberStyles.Float, inv, out dv)) cfg.SlowFriction = dv;
                }
                else if (string.Equals(key, "FlickFriction", StringComparison.OrdinalIgnoreCase))
                {
                    if (double.TryParse(val, NumberStyles.Float, inv, out dv)) cfg.FlickFriction = dv;
                }
                else if (string.Equals(key, "AttackRate", StringComparison.OrdinalIgnoreCase))
                {
                    if (double.TryParse(val, NumberStyles.Float, inv, out dv)) cfg.AttackRate = dv;
                }
                else if (string.Equals(key, "StopVelocity", StringComparison.OrdinalIgnoreCase))
                {
                    if (double.TryParse(val, NumberStyles.Float, inv, out dv)) cfg.StopVelocity = dv;
                }
                else if (string.Equals(key, "ExcludedProcesses", StringComparison.OrdinalIgnoreCase))
                {
                    cfg.ExcludedProcesses = val;
                }
            }

            cfg.Clamp();
            return cfg;
        }

        public string Serialize()
        {
            CultureInfo inv = CultureInfo.InvariantCulture;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# SmoothScrollM590 Configuration");
            sb.AppendLine("# Edit and click \"Reload Config\" from the tray menu to apply live.");
            sb.AppendLine();
            sb.AppendLine("Preset=" + Preset);
            sb.AppendLine("Enabled=" + (Enabled ? "true" : "false"));
            sb.AppendLine("SmoothHorizontal=" + (SmoothHorizontal ? "true" : "false"));
            sb.AppendLine("TargetHz=" + TargetHz.ToString(inv));
            sb.AppendLine("BaseSpeed=" + BaseSpeed.ToString("0.0####", inv));
            sb.AppendLine("FlickGain=" + FlickGain.ToString("0.0####", inv));
            sb.AppendLine("SlowFriction=" + SlowFriction.ToString("0.0####", inv));
            sb.AppendLine("FlickFriction=" + FlickFriction.ToString("0.0####", inv));
            sb.AppendLine("AttackRate=" + AttackRate.ToString("0.0####", inv));
            sb.AppendLine("StopVelocity=" + StopVelocity.ToString("0.0####", inv));
            sb.AppendLine("ExcludedProcesses=" + (ExcludedProcesses ?? string.Empty));
            return sb.ToString();
        }

        public static SmoothConfig Load(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    return Parse(File.ReadAllLines(path, Encoding.UTF8));
                }
            }
            catch
            {
                // Fall back to defaults if file cannot be read.
            }

            SmoothConfig defaults = new SmoothConfig();
            defaults.Save(path);
            return defaults;
        }

        public void Save(string path)
        {
            try
            {
                Clamp();
                File.WriteAllText(path, Serialize(), Encoding.UTF8);
            }
            catch
            {
                // Ignore transient write failures.
            }
        }
    }

    internal sealed class ScrollAxisEngine
    {
        private const double SlowRate = 4.0;
        private const double FastRate = 32.0;
        private const double ResetGapMs = 280.0;

        private double _pendingImpulse;
        private double _velocity;
        private double _carry;
        private double _activeFriction = 13.5;
        private double _smoothedRate;
        private long _lastInputTicks;
        private int _lastSign;

        public bool IsActive
        {
            get { return Math.Abs(_pendingImpulse) >= 0.05 || Math.Abs(_velocity) >= 0.05 || Math.Abs(_carry) >= 0.5; }
        }

        public void Reset()
        {
            _pendingImpulse = 0.0;
            _velocity = 0.0;
            _carry = 0.0;
            _smoothedRate = 0.0;
            _lastInputTicks = 0;
            _lastSign = 0;
        }

        public double AddInput(int delta, long nowTicks, double freq, SmoothConfig cfg)
        {
            if (delta == 0)
            {
                return 0.0;
            }

            int sign = Math.Sign(delta);
            if (!IsActive)
            {
                _activeFriction = cfg.SlowFriction;
            }

            if ((_pendingImpulse != 0.0 && Math.Sign(_pendingImpulse) != sign) ||
                (_velocity != 0.0 && Math.Sign(_velocity) != sign))
            {
                _pendingImpulse = 0.0;
                _velocity = 0.0;
                _carry = 0.0;
                _smoothedRate = 0.0;
                _activeFriction = cfg.SlowFriction;
            }

            if (_lastInputTicks != 0 && _lastSign == sign)
            {
                double elapsedMs = (nowTicks - _lastInputTicks) * 1000.0 / freq;
                if (elapsedMs > 0.0 && elapsedMs < ResetGapMs)
                {
                    double instRate = 1000.0 / Math.Max(elapsedMs, 8.0);
                    _smoothedRate = (_smoothedRate <= 0.0)
                        ? (instRate * 0.75)
                        : (_smoothedRate * 0.45 + instRate * 0.55);
                }
                else
                {
                    _smoothedRate = 0.0;
                }
            }
            else
            {
                _smoothedRate = 0.0;
            }

            double t = (_smoothedRate - SlowRate) / (FastRate - SlowRate);
            if (t < 0.0) t = 0.0;
            if (t > 1.0) t = 1.0;

            double gain = cfg.BaseSpeed * (1.0 + cfg.FlickGain * Math.Pow(t, 1.5));
            double targetFriction = cfg.SlowFriction + (cfg.FlickFriction - cfg.SlowFriction) * Math.Pow(t, 0.75);
            if (t > 0.0 && targetFriction < _activeFriction)
            {
                _activeFriction = targetFriction;
            }

            double added = delta * gain;
            _pendingImpulse += added;
            _lastInputTicks = nowTicks;
            _lastSign = sign;
            return added;
        }

        public int Step(double dt, SmoothConfig cfg)
        {
            if (!IsActive)
            {
                return 0;
            }

            double friction = (_activeFriction > 0.5) ? _activeFriction : cfg.SlowFriction;

            double attackFrac = 1.0 - Math.Exp(-cfg.AttackRate * dt);
            double transfer = _pendingImpulse * attackFrac;
            _pendingImpulse -= transfer;
            if (Math.Abs(_pendingImpulse) < 0.01)
            {
                transfer += _pendingImpulse;
                _pendingImpulse = 0.0;
            }
            _velocity += transfer * friction;

            double decay = Math.Exp(-friction * dt);
            double newVelocity = _velocity * decay;
            double step = (_velocity - newVelocity) / friction;
            _velocity = newVelocity;

            _carry += step;
            if (Math.Abs(_pendingImpulse) < 0.05 && Math.Abs(_velocity) < cfg.StopVelocity)
            {
                double finalRem = _carry + _pendingImpulse + (_velocity / friction);
                int flush = (int)Math.Round(finalRem);
                _pendingImpulse = 0.0;
                _velocity = 0.0;
                _carry = 0.0;
                _activeFriction = cfg.SlowFriction;
                return flush;
            }

            int emit = (int)Math.Truncate(_carry);
            _carry -= emit;
            return emit;
        }
    }

    internal static class NativeMethods
    {
        public const int WH_MOUSE_LL = 14;
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_RBUTTONDOWN = 0x0204;
        public const int WM_MBUTTONDOWN = 0x0207;
        public const int WM_MOUSEWHEEL = 0x020A;
        public const int WM_MOUSEHWHEEL = 0x020E;

        public const uint INPUT_MOUSE = 0;
        public const uint MOUSEEVENTF_WHEEL = 0x0800;
        public const uint MOUSEEVENTF_HWHEEL = 0x1000;

        public const int VK_CONTROL = 0x11;
        public const int VK_MENU = 0x12;

        public const uint GA_ROOT = 2;
        public const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
        public const uint TOKEN_QUERY = 0x0008;
        public const int TokenElevation = 20;

        public const uint ATTACH_PARENT_PROCESS = 0xFFFFFFFF;

        public static readonly IntPtr MAGIC_TAG = new IntPtr(0x534D5343);

        public delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct InputUnion
        {
            [FieldOffset(0)]
            public MOUSEINPUT mi;
            [FieldOffset(0)]
            public KEYBDINPUT ki;
            [FieldOffset(0)]
            public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public InputUnion U;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct TOKEN_ELEVATION
        {
            public uint TokenIsElevated;
        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        public static extern IntPtr WindowFromPoint(POINT point);

        [DllImport("user32.dll")]
        public static extern IntPtr GetAncestor(IntPtr hwnd, uint gaFlags);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint dwDesiredAccess, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, uint dwProcessId);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool QueryFullProcessImageName(IntPtr hProcess, int dwFlags, StringBuilder lpExeName, ref int lpdwSize);

        [DllImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool OpenProcessToken(IntPtr ProcessHandle, uint DesiredAccess, out IntPtr TokenHandle);

        [DllImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetTokenInformation(IntPtr TokenHandle, int TokenInformationClass, out TOKEN_ELEVATION TokenInformation, int TokenInformationLength, out int ReturnLength);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CloseHandle(IntPtr hObject);

        [DllImport("winmm.dll")]
        public static extern uint timeBeginPeriod(uint uPeriod);

        [DllImport("winmm.dll")]
        public static extern uint timeEndPeriod(uint uPeriod);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool AttachConsole(uint dwProcessId);
    }

    internal static class SelfTest
    {
        public static int Run()
        {
            if (!Console.IsOutputRedirected)
            {
                try
                {
                    NativeMethods.AttachConsole(NativeMethods.ATTACH_PARENT_PROCESS);
                }
                catch
                {
                    // Ignore attach failure.
                }
            }

            int failed = 0;

            failed += Check("INPUT struct size", TestInputStructSize());
            failed += Check("Slow 1-notch precision", TestSlowOneNotch());
            failed += Check("Fast 6-notch flick vs slow contrast", TestFastFlickContrast());
            failed += Check("Instant direction reversal", TestDirectionReversal());
            failed += Check("Config parse/serialize round-trip", TestConfigRoundTrip());

            Console.WriteLine(failed == 0
                ? "SELFTEST RESULT: ALL 5 PASSED"
                : "SELFTEST RESULT: " + failed.ToString(CultureInfo.InvariantCulture) + " FAILED");
            return failed == 0 ? 0 : 1;
        }

        private static int Check(string name, string error)
        {
            if (error == null)
            {
                Console.WriteLine("[PASS] " + name);
                return 0;
            }
            Console.WriteLine("[FAIL] " + name + ": " + error);
            return 1;
        }

        private static string TestInputStructSize()
        {
            int actual = Marshal.SizeOf(typeof(NativeMethods.INPUT));
            int expected = (IntPtr.Size == 8) ? 40 : 28;
            if (actual != expected)
            {
                return "expected " + expected + " bytes, got " + actual;
            }
            return null;
        }

        private static string TestSlowOneNotch()
        {
            SmoothConfig cfg = new SmoothConfig();
            ScrollAxisEngine engine = new ScrollAxisEngine();
            double freq = Stopwatch.Frequency;
            double dt = 1.0 / 120.0;

            engine.AddInput(120, 1000, freq, cfg);

            int expectedTotal = (int)Math.Round(120.0 * cfg.BaseSpeed);
            int total = 0;
            int maxFrame = 0;
            int frames = 0;

            while (engine.IsActive && frames < 200)
            {
                int emit = engine.Step(dt, cfg);
                total += emit;
                if (Math.Abs(emit) > maxFrame) maxFrame = Math.Abs(emit);
                frames++;
            }

            Console.WriteLine("       (slow: total=" + total + ", peakFrame=" + maxFrame + ", frames=" + frames + ")");

            if (engine.IsActive)
            {
                return "did not settle within 200 frames (total=" + total + ")";
            }
            if (total != expectedTotal)
            {
                return "expected exact sum " + expectedTotal + ", got " + total;
            }
            if (maxFrame > 7)
            {
                return "peak single frame too high: " + maxFrame;
            }
            if (frames > 55)
            {
                return "expected crisp settle <= 55 frames, got " + frames;
            }
            return null;
        }

        private static string TestFastFlickContrast()
        {
            SmoothConfig cfg = new SmoothConfig();
            double freq = Stopwatch.Frequency;
            double dt = 1.0 / 120.0;

            // Measure slow 1-notch baseline.
            ScrollAxisEngine slow = new ScrollAxisEngine();
            slow.AddInput(120, 1000, freq, cfg);
            int slowTotal = 0;
            int slowFrames = 0;
            while (slow.IsActive && slowFrames < 200)
            {
                slowTotal += slow.Step(dt, cfg);
                slowFrames++;
            }

            // Simulate 6 notches spaced 28ms apart while stepping at 120Hz.
            ScrollAxisEngine fast = new ScrollAxisEngine();
            long nowTicks = 10000;
            long frameTicks = (long)(dt * freq);
            long intervalTicks = (long)(0.028 * freq);
            long nextInputTicks = nowTicks;
            int notchesSent = 0;
            int fastTotal = 0;
            int fastPeak = 0;
            int fastCoastFrames = 0;

            for (int f = 0; f < 600; f++)
            {
                if (notchesSent < 6 && nowTicks >= nextInputTicks)
                {
                    fast.AddInput(120, nowTicks, freq, cfg);
                    notchesSent++;
                    nextInputTicks = nowTicks + intervalTicks;
                }

                int emit = fast.Step(dt, cfg);
                fastTotal += emit;
                if (Math.Abs(emit) > fastPeak) fastPeak = Math.Abs(emit);
                if (notchesSent == 6)
                {
                    fastCoastFrames++;
                }

                nowTicks += frameTicks;
                if (notchesSent == 6 && !fast.IsActive)
                {
                    break;
                }
            }

            Console.WriteLine("       (fast: total=" + fastTotal + ", peakFrame=" + fastPeak + ", coastFrames=" + fastCoastFrames + ")");

            if (fast.IsActive)
            {
                return "fast flick did not settle within 600 frames";
            }
            if (fastTotal <= slowTotal * 6 * 1.8)
            {
                return "fast flick total (" + fastTotal + ") did not exceed 1.8x linear scale (" + (slowTotal * 6 * 1.8) + ")";
            }
            if (fastCoastFrames <= slowFrames * 2.5)
            {
                return "fast flick coast (" + fastCoastFrames + ") did not exceed 2.5x slow frames (" + (slowFrames * 2.5) + ")";
            }
            if (fastCoastFrames > 190)
            {
                return "expected tighter fast flick coast <= 190 frames, got " + fastCoastFrames;
            }
            return null;
        }

        private static string TestDirectionReversal()
        {
            SmoothConfig cfg = new SmoothConfig();
            ScrollAxisEngine engine = new ScrollAxisEngine();
            double freq = Stopwatch.Frequency;
            double dt = 1.0 / 120.0;

            engine.AddInput(120, 1000, freq, cfg);
            int posSum = 0;
            for (int i = 0; i < 8; i++)
            {
                posSum += engine.Step(dt, cfg);
            }
            if (posSum <= 0)
            {
                return "initial scroll did not emit positive delta";
            }

            long t2 = 1000 + (long)(0.05 * freq);
            engine.AddInput(-120, t2, freq, cfg);
            int negSum = 0;
            for (int i = 0; i < 3; i++)
            {
                negSum += engine.Step(dt, cfg);
            }
            if (negSum >= 0)
            {
                return "expected immediate negative emit on reversal within 3 frames, got " + negSum;
            }
            return null;
        }

        private static string TestConfigRoundTrip()
        {
            SmoothConfig orig = new SmoothConfig();
            orig.Preset = "Silky";
            orig.Enabled = false;
            orig.SmoothHorizontal = false;
            orig.TargetHz = 144;
            orig.BaseSpeed = 0.62;
            orig.FlickGain = 4.3;
            orig.SlowFriction = 9.25;
            orig.FlickFriction = 2.15;
            orig.AttackRate = 24.5;
            orig.StopVelocity = 5.25;
            orig.ExcludedProcesses = "cs2.exe, valorant";

            string text = orig.Serialize();
            SmoothConfig parsed = SmoothConfig.Parse(text.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None));

            if (parsed.Preset != orig.Preset ||
                parsed.Enabled != orig.Enabled ||
                parsed.SmoothHorizontal != orig.SmoothHorizontal ||
                parsed.TargetHz != orig.TargetHz ||
                Math.Abs(parsed.BaseSpeed - orig.BaseSpeed) > 0.0001 ||
                Math.Abs(parsed.FlickGain - orig.FlickGain) > 0.0001 ||
                Math.Abs(parsed.SlowFriction - orig.SlowFriction) > 0.0001 ||
                Math.Abs(parsed.FlickFriction - orig.FlickFriction) > 0.0001 ||
                Math.Abs(parsed.AttackRate - orig.AttackRate) > 0.0001 ||
                Math.Abs(parsed.StopVelocity - orig.StopVelocity) > 0.0001 ||
                parsed.ExcludedProcesses != orig.ExcludedProcesses)
            {
                return "round-trip mismatch";
            }

            HashSet<string> excluded = parsed.BuildExcludedSet();
            if (!excluded.Contains("cs2") || !excluded.Contains("valorant"))
            {
                return "excluded process normalization failed";
            }
            return null;
        }
    }

    internal sealed class SmoothScrollController : IDisposable
    {
        private readonly object _stateLock = new object();
        private readonly ScrollAxisEngine _vertical = new ScrollAxisEngine();
        private readonly ScrollAxisEngine _horizontal = new ScrollAxisEngine();
        private readonly AutoResetEvent _wakeEvent = new AutoResetEvent(false);
        private readonly double _stopwatchFreq = Stopwatch.Frequency;
        private readonly bool _isSelfElevated;

        private volatile SmoothConfig _config;
        private volatile HashSet<string> _excludedSet;
        private volatile bool _stopRequested;
        private volatile bool _anyActive;

        private IntPtr _hookHandle = IntPtr.Zero;
        private static NativeMethods.LowLevelMouseProc _hookDelegate;

        private Thread _workerThread;

        private IntPtr _cachedRootHwnd = IntPtr.Zero;
        private bool _cachedPassThrough;

        public SmoothScrollController(SmoothConfig initialConfig)
        {
            _config = initialConfig.Clone();
            _excludedSet = _config.BuildExcludedSet();
            _isSelfElevated = CheckSelfElevated();
        }

        public SmoothConfig GetConfigSnapshot()
        {
            return _config.Clone();
        }

        public void UpdateConfig(SmoothConfig newConfig, bool resetAxes)
        {
            SmoothConfig clone = newConfig.Clone();
            clone.Clamp();
            _excludedSet = clone.BuildExcludedSet();
            _config = clone;

            lock (_stateLock)
            {
                _cachedRootHwnd = IntPtr.Zero;
                if (resetAxes || !clone.Enabled)
                {
                    _vertical.Reset();
                    _horizontal.Reset();
                    _anyActive = false;
                }
            }
        }

        public void Start()
        {
            if (_workerThread != null)
            {
                return;
            }

            _stopRequested = false;
            _workerThread = new Thread(WorkerLoop);
            _workerThread.IsBackground = true;
            _workerThread.Priority = ThreadPriority.AboveNormal;
            _workerThread.Name = "SmoothScrollM590Worker";
            _workerThread.Start();

            _hookDelegate = HookCallback;
            using (Process proc = Process.GetCurrentProcess())
            using (ProcessModule mod = proc.MainModule)
            {
                IntPtr hMod = NativeMethods.GetModuleHandle(mod != null ? mod.ModuleName : null);
                _hookHandle = NativeMethods.SetWindowsHookEx(NativeMethods.WH_MOUSE_LL, _hookDelegate, hMod, 0);
            }

            if (_hookHandle == IntPtr.Zero)
            {
                int err = Marshal.GetLastWin32Error();
                throw new InvalidOperationException("Failed to install WH_MOUSE_LL mouse hook (Win32 error " + err + ").");
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            try
            {
                SmoothConfig cfg = _config;
                if (nCode >= 0 && cfg.Enabled)
                {
                    int msg = wParam.ToInt32();

                    // Click-to-brake: stop an active coast immediately like touching a trackpad, without swallowing the click.
                    if (_anyActive && (msg == NativeMethods.WM_LBUTTONDOWN || msg == NativeMethods.WM_RBUTTONDOWN || msg == NativeMethods.WM_MBUTTONDOWN))
                    {
                        lock (_stateLock)
                        {
                            _vertical.Reset();
                            _horizontal.Reset();
                            _anyActive = false;
                        }
                        return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
                    }

                    bool isVert = (msg == NativeMethods.WM_MOUSEWHEEL);
                    bool isHorz = (cfg.SmoothHorizontal && msg == NativeMethods.WM_MOUSEHWHEEL);

                    if (isVert || isHorz)
                    {
                        NativeMethods.MSLLHOOKSTRUCT info = (NativeMethods.MSLLHOOKSTRUCT)Marshal.PtrToStructure(
                            lParam, typeof(NativeMethods.MSLLHOOKSTRUCT));

                        if (info.dwExtraInfo != NativeMethods.MAGIC_TAG)
                        {
                            short delta = unchecked((short)((info.mouseData >> 16) & 0xFFFF));

                            // Preserve trackpads and hi-res wheels (sub-120 deltas).
                            if (delta != 0 && Math.Abs((int)delta) >= 120 && (delta % 120 == 0))
                            {
                                // Preserve Ctrl+Scroll / Alt+Scroll zoom shortcuts.
                                bool ctrlDown = (NativeMethods.GetAsyncKeyState(NativeMethods.VK_CONTROL) & 0x8000) != 0;
                                bool altDown = (NativeMethods.GetAsyncKeyState(NativeMethods.VK_MENU) & 0x8000) != 0;

                                if (!ctrlDown && !altDown && !ShouldPassThroughForWindow(info.pt))
                                {
                                    long nowTicks = Stopwatch.GetTimestamp();
                                    lock (_stateLock)
                                    {
                                        if (isVert)
                                        {
                                            _vertical.AddInput(delta, nowTicks, _stopwatchFreq, cfg);
                                        }
                                        else
                                        {
                                            _horizontal.AddInput(delta, nowTicks, _stopwatchFreq, cfg);
                                        }
                                        _anyActive = true;
                                    }
                                    _wakeEvent.Set();
                                    return (IntPtr)1;
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // Never allow an exception to escape a low-level Windows hook.
            }

            return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
        }

        private bool ShouldPassThroughForWindow(NativeMethods.POINT pt)
        {
            IntPtr hwnd = NativeMethods.WindowFromPoint(pt);
            if (hwnd == IntPtr.Zero)
            {
                return false;
            }

            IntPtr root = NativeMethods.GetAncestor(hwnd, NativeMethods.GA_ROOT);
            if (root == IntPtr.Zero)
            {
                root = hwnd;
            }

            if (root == _cachedRootHwnd)
            {
                return _cachedPassThrough;
            }

            bool passThrough = InspectWindowPassThrough(root);
            _cachedRootHwnd = root;
            _cachedPassThrough = passThrough;
            return passThrough;
        }

        private bool InspectWindowPassThrough(IntPtr rootHwnd)
        {
            uint pid;
            NativeMethods.GetWindowThreadProcessId(rootHwnd, out pid);
            if (pid == 0)
            {
                return false;
            }

            IntPtr hProc = IntPtr.Zero;
            IntPtr hToken = IntPtr.Zero;
            try
            {
                hProc = NativeMethods.OpenProcess(NativeMethods.PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
                if (hProc == IntPtr.Zero)
                {
                    // Access denied typically means protected/elevated process; do not swallow its wheel events.
                    return !_isSelfElevated;
                }

                HashSet<string> excluded = _excludedSet;
                if (excluded != null && excluded.Count > 0)
                {
                    StringBuilder pathBuf = new StringBuilder(1024);
                    int size = pathBuf.Capacity;
                    if (NativeMethods.QueryFullProcessImageName(hProc, 0, pathBuf, ref size))
                    {
                        string baseName = Path.GetFileNameWithoutExtension(pathBuf.ToString());
                        if (baseName != null && excluded.Contains(baseName))
                        {
                            return true;
                        }
                    }
                }

                if (!_isSelfElevated)
                {
                    if (!NativeMethods.OpenProcessToken(hProc, NativeMethods.TOKEN_QUERY, out hToken))
                    {
                        return true;
                    }

                    NativeMethods.TOKEN_ELEVATION elevation;
                    int retLen;
                    if (!NativeMethods.GetTokenInformation(
                        hToken,
                        NativeMethods.TokenElevation,
                        out elevation,
                        Marshal.SizeOf(typeof(NativeMethods.TOKEN_ELEVATION)),
                        out retLen))
                    {
                        return true;
                    }

                    if (elevation.TokenIsElevated != 0)
                    {
                        return true;
                    }
                }

                return false;
            }
            catch
            {
                return !_isSelfElevated;
            }
            finally
            {
                if (hToken != IntPtr.Zero) NativeMethods.CloseHandle(hToken);
                if (hProc != IntPtr.Zero) NativeMethods.CloseHandle(hProc);
            }
        }

        private void WorkerLoop()
        {
            NativeMethods.INPUT[] inputs = new NativeMethods.INPUT[2];
            int inputSize = Marshal.SizeOf(typeof(NativeMethods.INPUT));

            while (!_stopRequested)
            {
                _wakeEvent.WaitOne();
                if (_stopRequested)
                {
                    break;
                }

                bool periodActive = false;
                try
                {
                    NativeMethods.timeBeginPeriod(1);
                    periodActive = true;

                    long lastFrameTicks = Stopwatch.GetTimestamp();

                    while (!_stopRequested)
                    {
                        SmoothConfig cfg = _config;
                        if (!cfg.Enabled)
                        {
                            lock (_stateLock)
                            {
                                _vertical.Reset();
                                _horizontal.Reset();
                                _anyActive = false;
                            }
                            break;
                        }

                        long nowTicks = Stopwatch.GetTimestamp();
                        double dt = (nowTicks - lastFrameTicks) / _stopwatchFreq;
                        lastFrameTicks = nowTicks;

                        if (dt < 0.001) dt = 0.001;
                        if (dt > 0.05) dt = 0.05;

                        int emitV = 0;
                        int emitH = 0;
                        bool active = false;

                        lock (_stateLock)
                        {
                            emitV = _vertical.Step(dt, cfg);
                            emitH = _horizontal.Step(dt, cfg);
                            active = _vertical.IsActive || _horizontal.IsActive;
                            _anyActive = active;
                        }

                        uint count = 0;
                        if (emitV != 0)
                        {
                            inputs[count].type = NativeMethods.INPUT_MOUSE;
                            inputs[count].U.mi.dx = 0;
                            inputs[count].U.mi.dy = 0;
                            inputs[count].U.mi.mouseData = unchecked((uint)emitV);
                            inputs[count].U.mi.dwFlags = NativeMethods.MOUSEEVENTF_WHEEL;
                            inputs[count].U.mi.time = 0;
                            inputs[count].U.mi.dwExtraInfo = NativeMethods.MAGIC_TAG;
                            count++;
                        }

                        if (emitH != 0)
                        {
                            inputs[count].type = NativeMethods.INPUT_MOUSE;
                            inputs[count].U.mi.dx = 0;
                            inputs[count].U.mi.dy = 0;
                            inputs[count].U.mi.mouseData = unchecked((uint)emitH);
                            inputs[count].U.mi.dwFlags = NativeMethods.MOUSEEVENTF_HWHEEL;
                            inputs[count].U.mi.time = 0;
                            inputs[count].U.mi.dwExtraInfo = NativeMethods.MAGIC_TAG;
                            count++;
                        }

                        if (count > 0)
                        {
                            NativeMethods.SendInput(count, inputs, inputSize);
                        }

                        if (!active)
                        {
                            break;
                        }

                        double targetFrameMs = 1000.0 / cfg.TargetHz;
                        double elapsedMs = (Stopwatch.GetTimestamp() - nowTicks) * 1000.0 / _stopwatchFreq;
                        double remainingMs = targetFrameMs - elapsedMs;
                        if (remainingMs > 1.0)
                        {
                            Thread.Sleep((int)Math.Floor(remainingMs));
                        }
                        else if (remainingMs > 0.0)
                        {
                            Thread.Sleep(1);
                        }
                    }
                }
                finally
                {
                    if (periodActive)
                    {
                        NativeMethods.timeEndPeriod(1);
                    }
                }
            }
        }

        private static bool CheckSelfElevated()
        {
            try
            {
                using (WindowsIdentity id = WindowsIdentity.GetCurrent())
                {
                    WindowsPrincipal principal = new WindowsPrincipal(id);
                    return principal.IsInRole(WindowsBuiltInRole.Administrator);
                }
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            _stopRequested = true;
            _wakeEvent.Set();

            if (_hookHandle != IntPtr.Zero)
            {
                NativeMethods.UnhookWindowsHookEx(_hookHandle);
                _hookHandle = IntPtr.Zero;
            }

            if (_workerThread != null)
            {
                if (!_workerThread.Join(1000))
                {
                    try { _workerThread.Abort(); } catch { }
                }
                _workerThread = null;
            }

            _wakeEvent.Close();
        }
    }

    internal sealed class TrayApplicationContext : ApplicationContext
    {
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunValueName = "SmoothScrollM590";

        private readonly string _configPath;
        private readonly SmoothScrollController _controller;
        private SmoothConfig _config;

        private readonly NotifyIcon _notifyIcon;
        private readonly Icon _activeIcon;
        private readonly Icon _pausedIcon;

        private readonly ToolStripMenuItem _enabledItem;
        private readonly ToolStripMenuItem _presetTrackpadItem;
        private readonly ToolStripMenuItem _presetSnappyItem;
        private readonly ToolStripMenuItem _presetSilkyItem;
        private readonly ToolStripMenuItem _startupItem;

        private bool _disposed;

        public TrayApplicationContext(string configPath)
        {
            _configPath = configPath;
            _config = SmoothConfig.Load(_configPath);
            _controller = new SmoothScrollController(_config);

            _activeIcon = CreateTrayIcon(true);
            _pausedIcon = CreateTrayIcon(false);

            ContextMenuStrip menu = new ContextMenuStrip();

            _enabledItem = new ToolStripMenuItem("Enabled", null, OnToggleEnabled);
            menu.Items.Add(_enabledItem);

            ToolStripMenuItem presetMenu = new ToolStripMenuItem("Preset");
            _presetTrackpadItem = new ToolStripMenuItem("Trackpad (Default)", null, OnSelectTrackpad);
            _presetSnappyItem = new ToolStripMenuItem("Snappy", null, OnSelectSnappy);
            _presetSilkyItem = new ToolStripMenuItem("Silky (Long Glide)", null, OnSelectSilky);
            presetMenu.DropDownItems.Add(_presetTrackpadItem);
            presetMenu.DropDownItems.Add(_presetSnappyItem);
            presetMenu.DropDownItems.Add(_presetSilkyItem);
            menu.Items.Add(presetMenu);

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("Open config.ini", null, OnOpenConfig));
            menu.Items.Add(new ToolStripMenuItem("Reload Config", null, OnReloadConfig));
            menu.Items.Add(new ToolStripSeparator());

            _startupItem = new ToolStripMenuItem("Start with Windows", null, OnToggleStartup);
            menu.Items.Add(_startupItem);

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("Exit", null, OnExit));

            _notifyIcon = new NotifyIcon();
            _notifyIcon.ContextMenuStrip = menu;
            _notifyIcon.Visible = true;
            _notifyIcon.DoubleClick += OnToggleEnabled;

            SyncUiState();
            _controller.Start();
        }

        private void SyncUiState()
        {
            _enabledItem.Checked = _config.Enabled;
            _presetTrackpadItem.Checked = string.Equals(_config.Preset, "Trackpad", StringComparison.OrdinalIgnoreCase);
            _presetSnappyItem.Checked = string.Equals(_config.Preset, "Snappy", StringComparison.OrdinalIgnoreCase);
            _presetSilkyItem.Checked = string.Equals(_config.Preset, "Silky", StringComparison.OrdinalIgnoreCase);
            _startupItem.Checked = IsStartupEnabled();

            _notifyIcon.Icon = _config.Enabled ? _activeIcon : _pausedIcon;
            string status = _config.Enabled ? ("On - " + _config.Preset) : "Paused";
            string tip = "SmoothScroll M590 (" + status + ")";
            if (tip.Length > 63) tip = tip.Substring(0, 63);
            _notifyIcon.Text = tip;
        }

        private void OnToggleEnabled(object sender, EventArgs e)
        {
            _config.Enabled = !_config.Enabled;
            _config.Save(_configPath);
            _controller.UpdateConfig(_config, true);
            SyncUiState();
        }

        private void OnSelectTrackpad(object sender, EventArgs e)
        {
            ApplyPreset("Trackpad");
        }

        private void OnSelectSnappy(object sender, EventArgs e)
        {
            ApplyPreset("Snappy");
        }

        private void OnSelectSilky(object sender, EventArgs e)
        {
            ApplyPreset("Silky");
        }

        private void ApplyPreset(string presetName)
        {
            _config.ApplyPreset(presetName);
            _config.Save(_configPath);
            _controller.UpdateConfig(_config, false);
            SyncUiState();
        }

        private void OnOpenConfig(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(_configPath))
                {
                    _config.Save(_configPath);
                }
                Process.Start("notepad.exe", "\"" + _configPath + "\"");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open config.ini:\n" + ex.Message, "SmoothScroll M590",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnReloadConfig(object sender, EventArgs e)
        {
            _config = SmoothConfig.Load(_configPath);
            _controller.UpdateConfig(_config, true);
            SyncUiState();
        }

        private void OnToggleStartup(object sender, EventArgs e)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
                {
                    if (key == null) return;
                    if (IsStartupEnabled())
                    {
                        key.DeleteValue(RunValueName, false);
                    }
                    else
                    {
                        key.SetValue(RunValueName, "\"" + Application.ExecutablePath + "\"");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update startup setting:\n" + ex.Message, "SmoothScroll M590",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            SyncUiState();
        }

        private static bool IsStartupEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
                {
                    if (key == null) return false;
                    object val = key.GetValue(RunValueName);
                    return val != null && val.ToString().Length > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private void OnExit(object sender, EventArgs e)
        {
            ExitThread();
        }

        protected override void ExitThreadCore()
        {
            if (!_disposed)
            {
                _disposed = true;
                _notifyIcon.Visible = false;
                _controller.Dispose();
                _notifyIcon.Dispose();
                _activeIcon.Dispose();
                _pausedIcon.Dispose();
            }
            base.ExitThreadCore();
        }

        private static Icon CreateTrayIcon(bool active)
        {
            using (Bitmap bmp = new Bitmap(32, 32))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                Color topColor = active ? Color.FromArgb(0, 180, 216) : Color.FromArgb(120, 130, 140);
                Color bottomColor = active ? Color.FromArgb(0, 119, 182) : Color.FromArgb(75, 85, 95);
                Color wheelColor = active ? Color.FromArgb(245, 252, 255) : Color.FromArgb(215, 220, 225);
                Color waveColor = active ? Color.FromArgb(144, 224, 239) : Color.FromArgb(170, 178, 186);

                using (GraphicsPath body = CreateRoundedRect(new RectangleF(6f, 2f, 20f, 28f), 9f))
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new RectangleF(6f, 2f, 20f, 28f), topColor, bottomColor, LinearGradientMode.Vertical))
                {
                    g.FillPath(brush, body);
                }

                // Subtle divider arcs representing smooth motion.
                using (Pen wavePen = new Pen(waveColor, 1.6f))
                {
                    wavePen.StartCap = LineCap.Round;
                    wavePen.EndCap = LineCap.Round;
                    g.DrawLine(wavePen, 16f, 6f, 16f, 8.5f);
                    g.DrawLine(wavePen, 16f, 20.5f, 16f, 23f);
                }

                // Scroll wheel pill.
                using (GraphicsPath wheel = CreateRoundedRect(new RectangleF(13.2f, 10f, 5.6f, 9f), 2.8f))
                using (SolidBrush wheelBrush = new SolidBrush(wheelColor))
                {
                    g.FillPath(wheelBrush, wheel);
                }

                // Soft motion chevron beneath wheel.
                using (Pen arrowPen = new Pen(wheelColor, 1.6f))
                {
                    arrowPen.StartCap = LineCap.Round;
                    arrowPen.EndCap = LineCap.Round;
                    g.DrawLine(arrowPen, 12.5f, 24.5f, 16f, 27f);
                    g.DrawLine(arrowPen, 16f, 27f, 19.5f, 24.5f);
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon temp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)temp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
        }

        private static GraphicsPath CreateRoundedRect(RectangleF bounds, float radius)
        {
            float d = radius * 2f;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    internal static class Program
    {
        private const string MutexName = @"Local\SmoothScrollM590_SingleInstance";

        [STAThread]
        private static int Main(string[] args)
        {
            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--selftest", StringComparison.OrdinalIgnoreCase))
                    {
                        return SelfTest.Run();
                    }
                }
            }

            bool createdNew;
            using (Mutex mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew)
                {
                    return 0;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                string exeDir = AppDomain.CurrentDomain.BaseDirectory;
                string configPath = Path.Combine(exeDir, "config.ini");

                try
                {
                    using (TrayApplicationContext context = new TrayApplicationContext(configPath))
                    {
                        Application.Run(context);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("SmoothScroll M590 encountered an error:\n" + ex.Message,
                        "SmoothScroll M590", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return 1;
                }

                GC.KeepAlive(mutex);
                return 0;
            }
        }
    }
}
