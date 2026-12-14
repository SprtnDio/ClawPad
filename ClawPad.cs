using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ClawPad
{
    static class Program
    {
        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main()
        {
            SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ToolbarForm());
        }
    }

    static class Native
    {
        public const int WS_EX_NOACTIVATE = 0x08000000;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_TOPMOST = 0x00000008;

        public const int WM_MOUSEACTIVATE = 0x0021;
        public const int MA_NOACTIVATE = 3;

        public const int WM_POINTERUPDATE = 0x0245;
        public const int WM_POINTERDOWN = 0x0246;
        public const int WM_POINTERUP = 0x0247;
        public const int WM_POINTERENTER = 0x0249;
        public const int WM_POINTERLEAVE = 0x024A;
        public const int WM_POINTERACTIVATE = 0x024B;
        public const int WM_POINTERCAPTURECHANGED = 0x024C;
        public const int PA_NOACTIVATE = 3;

        public const int WM_HOTKEY = 0x0312;

        public const int PT_TOUCH = 2;
        public const int PT_PEN = 3;

        public const uint INPUT_MOUSE = 0;
        public const uint INPUT_KEYBOARD = 1;

        public const uint MOUSEEVENTF_MOVE = 0x0001;
        public const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        public const uint MOUSEEVENTF_LEFTUP = 0x0004;
        public const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
        public const uint MOUSEEVENTF_RIGHTUP = 0x0010;
        public const uint MOUSEEVENTF_MIDDLEDOWN = 0x0020;
        public const uint MOUSEEVENTF_MIDDLEUP = 0x0040;
        public const uint MOUSEEVENTF_WHEEL = 0x0800;

        public const uint KEYEVENTF_KEYUP = 0x0002;
        public const uint KEYEVENTF_UNICODE = 0x0004;

        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOACTIVATE = 0x0010;

        public static IntPtr LastGameHwnd = IntPtr.Zero;
        public static Point LastCanvasCursor = new Point(
            Screen.PrimaryScreen.Bounds.Width / 2,
            Screen.PrimaryScreen.Bounds.Height / 2);
        public static readonly uint MyPid = (uint)Process.GetCurrentProcess().Id;

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int X; public int Y; }

        [StructLayout(LayoutKind.Sequential)]
        public struct POINTER_INFO
        {
            public uint pointerType;
            public uint pointerId;
            public uint frameId;
            public uint pointerFlags;
            public IntPtr sourceDevice;
            public IntPtr hwndTarget;
            public POINT ptPixelLocation;
            public POINT ptHimetricLocation;
            public POINT ptPixelLocationRaw;
            public POINT ptHimetricLocationRaw;
            public uint dwTime;
            public uint historyCount;
            public int InputData;
            public uint dwKeyStates;
            public ulong PerformanceCount;
            public int ButtonChangeType;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public InputUnion U;
            public static int Size { get { return Marshal.SizeOf(typeof(INPUT)); } }
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct InputUnion
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
            [FieldOffset(0)] public HARDWAREINPUT hi;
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

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool GetPointerInfo(uint pointerId, out POINTER_INFO pointerInfo);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        public static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [DllImport("user32.dll")]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetMessageExtraInfo();

        [DllImport("user32.dll")]
        public static extern bool SetCursorPos(int X, int Y);

        public static bool IsTouchPromotedMouse()
        {
            long extra = GetMessageExtraInfo().ToInt64();
            return (extra & 0xFFFFFF00L) == 0xFF515700L;
        }

        public static void SendMouseMove(int dx, int dy)
        {
            INPUT[] inputs = new INPUT[1];
            inputs[0].type = INPUT_MOUSE;
            inputs[0].U.mi.dx = dx;
            inputs[0].U.mi.dy = dy;
            inputs[0].U.mi.dwFlags = MOUSEEVENTF_MOVE;
            SendInput(1, inputs, INPUT.Size);
        }

        public static void SendMouseFlag(uint flag, uint mouseData = 0)
        {
            INPUT[] inputs = new INPUT[1];
            inputs[0].type = INPUT_MOUSE;
            inputs[0].U.mi.dwFlags = flag;
            inputs[0].U.mi.mouseData = mouseData;
            SendInput(1, inputs, INPUT.Size);
        }

        public static void SendKey(ushort vk, bool down)
        {
            INPUT[] inputs = new INPUT[1];
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].U.ki.wVk = vk;
            inputs[0].U.ki.wScan = (ushort)MapVirtualKey(vk, 0);
            inputs[0].U.ki.dwFlags = down ? 0u : KEYEVENTF_KEYUP;
            SendInput(1, inputs, INPUT.Size);
        }

        public static void SendUnicodeChar(char ch)
        {
            INPUT[] inputs = new INPUT[2];
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].U.ki.wVk = 0;
            inputs[0].U.ki.wScan = ch;
            inputs[0].U.ki.dwFlags = KEYEVENTF_UNICODE;

            inputs[1].type = INPUT_KEYBOARD;
            inputs[1].U.ki.wVk = 0;
            inputs[1].U.ki.wScan = ch;
            inputs[1].U.ki.dwFlags = KEYEVENTF_UNICODE | KEYEVENTF_KEYUP;

            SendInput(2, inputs, INPUT.Size);
        }

        public static void SendTypedChar(char lowerChar, bool upper)
        {
            if (lowerChar >= 'a' && lowerChar <= 'z')
            {
                ushort vk = (ushort)char.ToUpperInvariant(lowerChar);
                if (upper) SendKey(0x10, true);
                SendKey(vk, true);
                SendKey(vk, false);
                if (upper) SendKey(0x10, false);
            }
            else if (lowerChar >= '0' && lowerChar <= '9')
            {
                ushort vk = (ushort)lowerChar;
                SendKey(vk, true);
                SendKey(vk, false);
            }
            else
            {
                SendUnicodeChar(lowerChar);
            }
        }

        public static void TrackOrRestoreFocus()
        {
            IntPtr fg = GetForegroundWindow();
            if (fg == IntPtr.Zero) return;

            uint pid;
            GetWindowThreadProcessId(fg, out pid);
            if (pid != MyPid)
            {
                LastGameHwnd = fg;
            }
            else if (LastGameHwnd != IntPtr.Zero && IsWindow(LastGameHwnd))
            {
                SetForegroundWindow(LastGameHwnd);
            }
        }
    }

    public class TrackpadSurface : Form
    {
        public double Sensitivity = 0.80;
        public bool TapAndDragEnabled = true;

        private const int TapMoveTolerancePx = 24;
        private const int TapMaxDurationMs = 280;
        private const int ReTouchWindowMs = 380;
        private const int ReTouchRadiusPx = 150;

        private class TouchState
        {
            public Point LastPos;
            public Point DownPos;
            public int DownTick;
            public bool Moved;
        }

        private readonly Dictionary<uint, TouchState> _touches = new Dictionary<uint, TouchState>();
        private uint _primaryId = 0;
        private double _accX = 0, _accY = 0;
        private int _lastTapTick = 0;
        private Point _lastTapPos = Point.Empty;
        private bool _isTapDragging = false;
        private bool _twoFingerPending = false;
        private bool _wasMultiTouch = false;

        // 2-Finger Pinch -> Brush Size (RMB + Horizontal Drag)
        private double _pinchLastDist = 0;
        private double _pinchTotalDelta = 0;
        private double _pinchAccumX = 0;
        private bool _pinchBrushActive = false;

        private Point _lastHoleCursor = new Point(-9999, -9999);

        public TrackpadSurface()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = Screen.PrimaryScreen.Bounds;
            BackColor = Color.Black;
            Opacity = 0.015;
            ShowInTaskbar = false;
            TopMost = true;
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= Native.WS_EX_NOACTIVATE | Native.WS_EX_TOOLWINDOW | Native.WS_EX_TOPMOST;
                return cp;
            }
        }

        public void SyncCursorHole()
        {
            if (Visible) UpdateCursorHole(Cursor.Position, false);
        }

        public void UpdateCursorHole(Point screenPt, bool force)
        {
            if (!Visible) return;
            if (!force && Math.Abs(screenPt.X - _lastHoleCursor.X) < 3 && Math.Abs(screenPt.Y - _lastHoleCursor.Y) < 3)
                return;

            _lastHoleCursor = screenPt;
            Point local = PointToClient(screenPt);
            var r = new Region(new Rectangle(0, 0, Width, Height));
            r.Exclude(new Rectangle(local.X - 22, local.Y - 22, 44, 44));
            Region old = this.Region;
            this.Region = r;
            if (old != null) old.Dispose();
        }

        public void CancelDrag()
        {
            _touches.Clear();
            _accX = 0;
            _accY = 0;
            _lastTapTick = 0;
            _twoFingerPending = false;
            _wasMultiTouch = false;
            _pinchAccumX = 0;

            if (_isTapDragging)
            {
                _isTapDragging = false;
                Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTUP);
            }
            if (_pinchBrushActive)
            {
                _pinchBrushActive = false;
                Native.SendMouseFlag(Native.MOUSEEVENTF_RIGHTUP);
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            Native.TrackOrRestoreFocus();
        }

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case Native.WM_MOUSEACTIVATE:
                    m.Result = (IntPtr)Native.MA_NOACTIVATE;
                    return;

                case Native.WM_POINTERACTIVATE:
                    m.Result = (IntPtr)Native.PA_NOACTIVATE;
                    return;

                case Native.WM_POINTERENTER:
                case Native.WM_POINTERLEAVE:
                    m.Result = IntPtr.Zero;
                    return;

                case Native.WM_POINTERDOWN:
                    HandlePointerDown((uint)(m.WParam.ToInt64() & 0xFFFF));
                    m.Result = IntPtr.Zero;
                    return;

                case Native.WM_POINTERUPDATE:
                    HandlePointerUpdate((uint)(m.WParam.ToInt64() & 0xFFFF));
                    m.Result = IntPtr.Zero;
                    return;

                case Native.WM_POINTERUP:
                case Native.WM_POINTERCAPTURECHANGED:
                    HandlePointerUp((uint)(m.WParam.ToInt64() & 0xFFFF));
                    m.Result = IntPtr.Zero;
                    return;
            }
            base.WndProc(ref m);
        }

        private double GetTwoFingerDist()
        {
            if (_touches.Count < 2) return 0;
            Point? p1 = null, p2 = null;
            foreach (var st in _touches.Values)
            {
                if (p1 == null) p1 = st.LastPos;
                else { p2 = st.LastPos; break; }
            }
            if (p1 == null || p2 == null) return 0;
            double dx = p1.Value.X - p2.Value.X;
            double dy = p1.Value.Y - p2.Value.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        private void HandlePointerDown(uint pid)
        {
            Native.POINTER_INFO pi;
            if (!Native.GetPointerInfo(pid, out pi)) return;
            if (pi.pointerType != Native.PT_TOUCH && pi.pointerType != Native.PT_PEN) return;

            Native.TrackOrRestoreFocus();
            UpdateCursorHole(Cursor.Position, false);

            Point p = new Point(pi.ptPixelLocation.X, pi.ptPixelLocation.Y);
            int now = Environment.TickCount;

            _touches[pid] = new TouchState
            {
                LastPos = p,
                DownPos = p,
                DownTick = now,
                Moved = false
            };

            if (_touches.Count == 1)
            {
                _primaryId = pid;
                _twoFingerPending = false;
                _wasMultiTouch = false;

                if (TapAndDragEnabled && _lastTapTick != 0 &&
                    unchecked(now - _lastTapTick) < ReTouchWindowMs &&
                    Math.Abs(p.X - _lastTapPos.X) < ReTouchRadiusPx &&
                    Math.Abs(p.Y - _lastTapPos.Y) < ReTouchRadiusPx)
                {
                    _lastTapTick = 0;
                    _isTapDragging = true;
                    Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTDOWN);
                }
            }
            else if (_touches.Count == 2)
            {
                _wasMultiTouch = true;
                _twoFingerPending = true;
                _pinchLastDist = GetTwoFingerDist();
                _pinchTotalDelta = 0;
                _pinchAccumX = 0;
                _pinchBrushActive = false;

                if (_isTapDragging)
                {
                    _isTapDragging = false;
                    Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTUP);
                }
            }
            else
            {
                _wasMultiTouch = true;
                _twoFingerPending = false;
            }
        }

        private void HandlePointerUpdate(uint pid)
        {
            TouchState st;
            if (!_touches.TryGetValue(pid, out st)) return;

            Native.POINTER_INFO pi;
            if (!Native.GetPointerInfo(pid, out pi)) return;

            Point p = new Point(pi.ptPixelLocation.X, pi.ptPixelLocation.Y);
            int dx = p.X - st.LastPos.X;
            int dy = p.Y - st.LastPos.Y;

            if (Math.Abs(p.X - st.DownPos.X) > TapMoveTolerancePx ||
                Math.Abs(p.Y - st.DownPos.Y) > TapMoveTolerancePx)
            {
                st.Moved = true;
                _twoFingerPending = false;
            }

            st.LastPos = p;

            if (_touches.Count == 2)
            {
                double dist = GetTwoFingerDist();
                double delta = dist - _pinchLastDist;
                _pinchLastDist = dist;

                // Filter gegen einzelne Touch-Sprünge beim Aufsetzen/Abheben
                if (Math.Abs(delta) > 80.0)
                    return;

                _pinchTotalDelta += Math.Abs(delta);

                if (!_pinchBrushActive && _pinchTotalDelta > 18.0)
                {
                    _pinchBrushActive = true;
                    _twoFingerPending = false;
                    UpdateCursorHole(Cursor.Position, true);
                    Native.SendMouseFlag(Native.MOUSEEVENTF_RIGHTDOWN);
                }

                if (_pinchBrushActive)
                {
                    double clamped = Math.Max(-22.0, Math.Min(22.0, delta));
                    _pinchAccumX += clamped * 0.95;
                    int mx = (int)Math.Truncate(_pinchAccumX);
                    if (mx != 0)
                    {
                        _pinchAccumX -= mx;
                        Point cur = Cursor.Position;
                        UpdateCursorHole(new Point(cur.X + mx, cur.Y), false);
                        Native.SendMouseMove(mx, 0);
                    }
                }
            }
            else if (pid == _primaryId && _touches.Count == 1 && (dx != 0 || dy != 0))
            {
                _accX += dx * Sensitivity;
                _accY += dy * Sensitivity;

                int mx = (int)Math.Truncate(_accX);
                int my = (int)Math.Truncate(_accY);

                if (mx != 0 || my != 0)
                {
                    _accX -= mx;
                    _accY -= my;
                    Point cur = Cursor.Position;
                    UpdateCursorHole(new Point(cur.X + mx, cur.Y + my), false);
                    Native.SendMouseMove(mx, my);
                }
            }
        }

        private void HandlePointerUp(uint pid)
        {
            TouchState st;
            if (!_touches.TryGetValue(pid, out st)) return;

            int now = Environment.TickCount;
            bool quickTap = !st.Moved && unchecked(now - st.DownTick) < TapMaxDurationMs;

            UpdateCursorHole(Cursor.Position, false);

            if (_pinchBrushActive)
            {
                _pinchBrushActive = false;
                _pinchAccumX = 0;
                Native.SendMouseFlag(Native.MOUSEEVENTF_RIGHTUP);
            }
            else if (_isTapDragging && pid == _primaryId)
            {
                _isTapDragging = false;
                _lastTapTick = 0;
                Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTUP);
            }
            else if (_twoFingerPending && _touches.Count == 2 && quickTap)
            {
                _twoFingerPending = false;
                _lastTapTick = 0;
                Native.SendMouseFlag(Native.MOUSEEVENTF_RIGHTDOWN);
                Native.SendMouseFlag(Native.MOUSEEVENTF_RIGHTUP);
            }
            else if (_touches.Count == 1 && !_wasMultiTouch && quickTap)
            {
                _lastTapTick = now;
                _lastTapPos = st.DownPos;
                Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTDOWN);
                Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTUP);
            }
            else
            {
                _lastTapTick = 0;
            }

            _touches.Remove(pid);
            if (_touches.Count == 1)
            {
                foreach (uint k in _touches.Keys) { _primaryId = k; break; }
                _accX = 0;
                _accY = 0;
            }
            else if (_touches.Count == 0)
            {
                _accX = 0;
                _accY = 0;
                _wasMultiTouch = false;
                _twoFingerPending = false;
            }
        }
    }

    public class TouchActionButton : Label
    {
        public Action OnPress;
        public Action OnRelease;
        public Action OnTap;
        public Action<Point> OnDragDelta;
        public bool RestoreCanvasOnTouch = true;

        private bool _active = false;
        private Point _lastDragScreen;
        private Color _normalBg;
        private Color _activeBg;

        public TouchActionButton(string text, Color normalBg, Color activeBg, int w, int h)
        {
            Text = text;
            _normalBg = normalBg;
            _activeBg = activeBg;
            BackColor = normalBg;
            ForeColor = Color.White;
            TextAlign = ContentAlignment.MiddleCenter;
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            Margin = new Padding(2);
            Width = w;
            Height = h;
        }

        public void SetHighlight(bool on, string newText = null)
        {
            if (newText != null) Text = newText;
            BackColor = on ? _activeBg : _normalBg;
        }

        private void TriggerDown(Point screenPt, bool isTouch)
        {
            if (_active) return;
            _active = true;
            _lastDragScreen = screenPt;
            BackColor = _activeBg;
            Native.TrackOrRestoreFocus();
            if (isTouch && RestoreCanvasOnTouch)
                Native.SetCursorPos(Native.LastCanvasCursor.X, Native.LastCanvasCursor.Y);
            if (OnPress != null) OnPress();
        }

        private void TriggerMove(Point screenPt)
        {
            if (_active && OnDragDelta != null)
            {
                int dx = screenPt.X - _lastDragScreen.X;
                int dy = screenPt.Y - _lastDragScreen.Y;
                if (dx != 0 || dy != 0)
                {
                    _lastDragScreen = screenPt;
                    OnDragDelta(new Point(dx, dy));
                }
            }
        }

        private void TriggerUp(bool isTouch)
        {
            if (!_active) return;
            _active = false;
            BackColor = _normalBg;
            if (isTouch && RestoreCanvasOnTouch)
                Native.SetCursorPos(Native.LastCanvasCursor.X, Native.LastCanvasCursor.Y);
            if (OnRelease != null) OnRelease();
            if (OnTap != null) OnTap();
            Native.TrackOrRestoreFocus();
        }

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case Native.WM_MOUSEACTIVATE:
                    m.Result = (IntPtr)Native.MA_NOACTIVATE;
                    return;
                case Native.WM_POINTERACTIVATE:
                    m.Result = (IntPtr)Native.PA_NOACTIVATE;
                    return;
                case Native.WM_POINTERDOWN:
                {
                    Native.POINTER_INFO pi;
                    Point pt = Native.GetPointerInfo((uint)(m.WParam.ToInt64() & 0xFFFF), out pi)
                        ? new Point(pi.ptPixelLocation.X, pi.ptPixelLocation.Y)
                        : Cursor.Position;
                    TriggerDown(pt, true);
                    m.Result = IntPtr.Zero;
                    return;
                }
                case Native.WM_POINTERUPDATE:
                {
                    if (_active && OnDragDelta != null)
                    {
                        Native.POINTER_INFO pi;
                        if (Native.GetPointerInfo((uint)(m.WParam.ToInt64() & 0xFFFF), out pi))
                            TriggerMove(new Point(pi.ptPixelLocation.X, pi.ptPixelLocation.Y));
                    }
                    m.Result = IntPtr.Zero;
                    return;
                }
                case Native.WM_POINTERUP:
                case Native.WM_POINTERCAPTURECHANGED:
                    TriggerUp(true);
                    m.Result = IntPtr.Zero;
                    return;
            }
            base.WndProc(ref m);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (Native.IsTouchPromotedMouse())
            {
                if (RestoreCanvasOnTouch)
                    Native.SetCursorPos(Native.LastCanvasCursor.X, Native.LastCanvasCursor.Y);
                return;
            }
            TriggerDown(Cursor.Position, false);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (Native.IsTouchPromotedMouse()) return;
            TriggerMove(Cursor.Position);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (Native.IsTouchPromotedMouse())
            {
                if (RestoreCanvasOnTouch)
                    Native.SetCursorPos(Native.LastCanvasCursor.X, Native.LastCanvasCursor.Y);
                return;
            }
            TriggerUp(false);
        }
    }

    public class TouchSlider : Control
    {
        public double MinValue = 0.20;
        public double MaxValue = 2.00;
        public double Step = 0.05;
        public double Value = 0.80;
        public string LabelPrefix = "SENS: ";
        public string LabelSuffix = "x";
        public bool AsPercent = false;
        public Color FillColor = Color.FromArgb(35, 130, 210);
        public Action<double> OnValueChanged;

        private bool _dragging = false;

        public TouchSlider(int w, int h)
        {
            DoubleBuffered = true;
            Width = w;
            Height = h;
            Margin = new Padding(2);
            BackColor = Color.FromArgb(40, 40, 50);
        }

        public void SetValueSilent(double val)
        {
            Value = Math.Max(MinValue, Math.Min(MaxValue, val));
            Invalidate();
        }

        private void SetFromLocalX(int x)
        {
            int pad = 10;
            double ratio = (double)(x - pad) / Math.Max(1, Width - 2 * pad);
            if (ratio < 0) ratio = 0;
            if (ratio > 1) ratio = 1;

            double raw = MinValue + ratio * (MaxValue - MinValue);
            double snapped = Math.Round(raw / Step) * Step;
            snapped = Math.Max(MinValue, Math.Min(MaxValue, snapped));

            if (Math.Abs(snapped - Value) > 0.001)
            {
                Value = snapped;
                Invalidate();
                if (OnValueChanged != null) OnValueChanged(Value);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int pad = 10;
            double ratio = (Value - MinValue) / Math.Max(0.001, MaxValue - MinValue);
            int fillW = (int)Math.Round(ratio * Math.Max(1, Width - 2 * pad));

            string txt = AsPercent
                ? LabelPrefix + Math.Round(Value * 100.0).ToString("0") + "%"
                : LabelPrefix + Value.ToString("0.00") + LabelSuffix;

            using (var bg = new SolidBrush(Color.FromArgb(42, 42, 54)))
            using (var fill = new SolidBrush(FillColor))
            using (var border = new Pen(Color.FromArgb(90, 95, 115), 1))
            using (var knob = new SolidBrush(Color.White))
            using (var textBrush = new SolidBrush(Color.White))
            using (var font = new Font("Segoe UI", 8.0f, FontStyle.Bold))
            {
                e.Graphics.FillRectangle(bg, 0, 0, Width, Height);
                e.Graphics.FillRectangle(fill, pad, 4, fillW, Height - 8);
                e.Graphics.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
                e.Graphics.FillRectangle(knob, pad + fillW - 3, 2, 6, Height - 4);

                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(txt, font, textBrush,
                    new RectangleF(0, 0, Width, Height), sf);
            }
        }

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case Native.WM_MOUSEACTIVATE:
                    m.Result = (IntPtr)Native.MA_NOACTIVATE;
                    return;
                case Native.WM_POINTERACTIVATE:
                    m.Result = (IntPtr)Native.PA_NOACTIVATE;
                    return;
                case Native.WM_POINTERDOWN:
                {
                    Native.POINTER_INFO pi;
                    if (Native.GetPointerInfo((uint)(m.WParam.ToInt64() & 0xFFFF), out pi))
                    {
                        _dragging = true;
                        Native.TrackOrRestoreFocus();
                        Point local = PointToClient(new Point(pi.ptPixelLocation.X, pi.ptPixelLocation.Y));
                        SetFromLocalX(local.X);
                    }
                    m.Result = IntPtr.Zero;
                    return;
                }
                case Native.WM_POINTERUPDATE:
                {
                    if (_dragging)
                    {
                        Native.POINTER_INFO pi;
                        if (Native.GetPointerInfo((uint)(m.WParam.ToInt64() & 0xFFFF), out pi))
                        {
                            Point local = PointToClient(new Point(pi.ptPixelLocation.X, pi.ptPixelLocation.Y));
                            SetFromLocalX(local.X);
                        }
                    }
                    m.Result = IntPtr.Zero;
                    return;
                }
                case Native.WM_POINTERUP:
                case Native.WM_POINTERCAPTURECHANGED:
                    _dragging = false;
                    Native.SetCursorPos(Native.LastCanvasCursor.X, Native.LastCanvasCursor.Y);
                    Native.TrackOrRestoreFocus();
                    m.Result = IntPtr.Zero;
                    return;
            }
            base.WndProc(ref m);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (Native.IsTouchPromotedMouse()) return;
            _dragging = true;
            SetFromLocalX(e.X);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (Native.IsTouchPromotedMouse()) return;
            if (_dragging) SetFromLocalX(e.X);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (Native.IsTouchPromotedMouse())
            {
                Native.SetCursorPos(Native.LastCanvasCursor.X, Native.LastCanvasCursor.Y);
                return;
            }
            _dragging = false;
        }
    }

    public class KeyboardForm : Form
    {
        private readonly List<Tuple<TouchActionButton, char>> _letterButtons = new List<Tuple<TouchActionButton, char>>();
        private TouchActionButton _btnShift;
        private int _shiftMode = 0; // 0 = lower, 1 = 1-shot shift, 2 = caps lock
        private Action _onCloseRequest;

        public KeyboardForm(int unitW, int keyH, Action onCloseRequest)
        {
            _onCloseRequest = onCloseRequest;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.FromArgb(20, 22, 28);
            Opacity = 0.92;
            TopMost = true;
            ShowInTaskbar = false;

            int gap = 2;
            int pad = 4;
            int step = unitW + gap;
            int totalW = pad * 2 + 11 * unitW + 10 * gap;
            int totalH = pad * 2 + 5 * keyH + 4 * gap;
            Size = new Size(totalW, totalH);

            Color keyBg = Color.FromArgb(48, 52, 64);
            Color keyAct = Color.FromArgb(80, 145, 220);
            Color fnBg = Color.FromArgb(62, 66, 82);

            Func<double, int> span = (units) => (int)Math.Round(units * unitW + (units - 1.0) * gap);

            string[] r0 = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" };
            for (int i = 0; i < r0.Length; i++)
                AddCharKey(r0[i][0], pad + i * step, pad, unitW, keyH, keyBg, keyAct);
            AddSpecialKey("⌫", pad + 10 * step, pad, unitW, keyH, Color.FromArgb(110, 55, 65), Color.FromArgb(180, 75, 90),
                () => SendVk(0x08));

            string[] r1 = { "q", "w", "e", "r", "t", "y", "u", "i", "o", "p", "?" };
            for (int i = 0; i < r1.Length; i++)
                AddCharKey(r1[i][0], pad + i * step, pad + stepY(1, keyH, gap), unitW, keyH, keyBg, keyAct);

            string[] r2 = { "a", "s", "d", "f", "g", "h", "j", "k", "l", "!", "." };
            for (int i = 0; i < r2.Length; i++)
                AddCharKey(r2[i][0], pad + i * step, pad + stepY(2, keyH, gap), unitW, keyH, keyBg, keyAct);

            int y3 = pad + stepY(3, keyH, gap);
            _btnShift = new TouchActionButton("⇧", fnBg, Color.FromArgb(40, 130, 215), span(1.5), keyH);
            _btnShift.Location = new Point(pad, y3);
            _btnShift.Margin = new Padding(0);
            _btnShift.OnTap = CycleShift;
            Controls.Add(_btnShift);

            string[] r3 = { "z", "x", "c", "v", "b", "n", "m", "," };
            double xCursor = pad + 1.5 * step;
            for (int i = 0; i < r3.Length; i++)
            {
                AddCharKey(r3[i][0], (int)Math.Round(xCursor), y3, unitW, keyH, keyBg, keyAct);
                xCursor += step;
            }
            AddSpecialKey("SEND", (int)Math.Round(xCursor), y3, span(1.5), keyH,
                Color.FromArgb(40, 125, 85), Color.FromArgb(55, 180, 115),
                () => { SendVk(0x0D); if (_onCloseRequest != null) _onCloseRequest(); });

            int y4 = pad + stepY(4, keyH, gap);
            var btnDrag = new TouchActionButton("≡", Color.FromArgb(42, 44, 54), Color.FromArgb(80, 85, 105), span(1.5), keyH);
            btnDrag.RestoreCanvasOnTouch = false;
            btnDrag.Location = new Point(pad, y4);
            btnDrag.Margin = new Padding(0);
            btnDrag.OnDragDelta = (d) => Location = new Point(Location.X + d.X, Location.Y + d.Y);
            Controls.Add(btnDrag);

            AddSpecialKey("ESC", pad + (int)Math.Round(1.5 * step), y4, span(1.5), keyH, fnBg, keyAct,
                () => { SendVk(0x1B); if (_onCloseRequest != null) _onCloseRequest(); });

            AddSpecialKey("SPACE", pad + 3 * step, y4, span(5.0), keyH, keyBg, keyAct,
                () => SendVk(0x20));

            AddCharKey('-', pad + 8 * step, y4, unitW, keyH, keyBg, keyAct);

            var btnHide = new TouchActionButton("HIDE", Color.FromArgb(115, 50, 50), Color.FromArgb(185, 65, 65), span(2.0), keyH);
            btnHide.RestoreCanvasOnTouch = false;
            btnHide.Location = new Point(pad + 9 * step, y4);
            btnHide.Margin = new Padding(0);
            btnHide.OnTap = () => { if (_onCloseRequest != null) _onCloseRequest(); };
            Controls.Add(btnHide);

            Rectangle scr = Screen.PrimaryScreen.Bounds;
            Location = new Point(scr.Left + (scr.Width - Width) / 2, scr.Bottom - Height - 6);
        }

        private int stepY(int row, int keyH, int gap) { return row * (keyH + gap); }

        private void AddCharKey(char ch, int x, int y, int w, int h, Color bg, Color act)
        {
            var b = new TouchActionButton(ch.ToString(), bg, act, w, h);
            b.Location = new Point(x, y);
            b.Margin = new Padding(0);
            b.OnTap = () =>
            {
                bool upper = (_shiftMode > 0);
                Native.TrackOrRestoreFocus();
                Native.SendTypedChar(ch, upper);
                if (_shiftMode == 1)
                {
                    _shiftMode = 0;
                    UpdateShiftVisuals();
                }
            };
            if (ch >= 'a' && ch <= 'z')
                _letterButtons.Add(Tuple.Create(b, ch));
            Controls.Add(b);
        }

        private void AddSpecialKey(string text, int x, int y, int w, int h, Color bg, Color act, Action action)
        {
            var b = new TouchActionButton(text, bg, act, w, h);
            b.Location = new Point(x, y);
            b.Margin = new Padding(0);
            b.OnTap = action;
            Controls.Add(b);
        }

        private void SendVk(ushort vk)
        {
            Native.TrackOrRestoreFocus();
            Native.SendKey(vk, true);
            Native.SendKey(vk, false);
        }

        private void CycleShift()
        {
            _shiftMode = (_shiftMode + 1) % 3;
            UpdateShiftVisuals();
        }

        private void UpdateShiftVisuals()
        {
            bool upper = (_shiftMode > 0);
            foreach (var item in _letterButtons)
                item.Item1.Text = upper ? char.ToUpperInvariant(item.Item2).ToString() : item.Item2.ToString();

            if (_shiftMode == 0) _btnShift.SetHighlight(false, "⇧");
            else if (_shiftMode == 1) _btnShift.SetHighlight(true, "SHIFT");
            else _btnShift.SetHighlight(true, "CAPS");
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= Native.WS_EX_NOACTIVATE | Native.WS_EX_TOOLWINDOW | Native.WS_EX_TOPMOST;
                return cp;
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            Native.TrackOrRestoreFocus();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_MOUSEACTIVATE) { m.Result = (IntPtr)Native.MA_NOACTIVATE; return; }
            if (m.Msg == Native.WM_POINTERACTIVATE) { m.Result = (IntPtr)Native.PA_NOACTIVATE; return; }
            base.WndProc(ref m);
        }
    }

    public class OrbitCircleControl : Control
    {
        public bool UseMiddleMouse = true;
        public double OrbitScale = 1.45;
        public Action BeforeOrbitStart;

        private bool _orbiting = false;
        private uint _activePid = 0;
        private Point _lastPt;
        private Point _dotPos;
        private double _accX = 0, _accY = 0;
        private bool _mmbDownSent = false;

        public OrbitCircleControl(int size)
        {
            DoubleBuffered = true;
            Width = size;
            Height = size;
            Margin = new Padding(0);
            BackColor = Color.FromArgb(24, 30, 42);
            _dotPos = new Point(size / 2, size / 2);
        }

        public void CancelOrbit()
        {
            _orbiting = false;
            _accX = 0;
            _accY = 0;
            if (_mmbDownSent)
            {
                _mmbDownSent = false;
                Native.SendMouseFlag(Native.MOUSEEVENTF_MIDDLEUP);
            }
            _dotPos = new Point(Width / 2, Height / 2);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int cx = Width / 2;
            int cy = Height / 2;

            using (var bg = new SolidBrush(Color.FromArgb(24, 32, 46)))
            using (var ring = new Pen(_orbiting ? Color.Cyan : Color.FromArgb(65, 165, 165), 3))
            using (var cross = new Pen(Color.FromArgb(60, 100, 120), 1))
            using (var dotBrush = new SolidBrush(_orbiting ? Color.Cyan : Color.FromArgb(140, 210, 210)))
            using (var textBrush = new SolidBrush(Color.White))
            using (var font = new Font("Segoe UI", 8.0f, FontStyle.Bold))
            {
                e.Graphics.FillEllipse(bg, 1, 1, Width - 3, Height - 3);
                e.Graphics.DrawEllipse(ring, 2, 2, Width - 5, Height - 5);
                e.Graphics.DrawLine(cross, cx, 10, cx, Height - 10);
                e.Graphics.DrawLine(cross, 10, cy, Width - 10, cy);

                int r = _orbiting ? 9 : 6;
                e.Graphics.FillEllipse(dotBrush, _dotPos.X - r, _dotPos.Y - r, r * 2, r * 2);

                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString("ORBIT", font, textBrush, new RectangleF(0, 8, Width, 20), sf);
            }
        }

        private void StartOrbit(Point screenPt, uint pid, bool isTouch)
        {
            if (_orbiting) return;
            _orbiting = true;
            _activePid = pid;
            _lastPt = screenPt;
            _accX = 0;
            _accY = 0;
            _dotPos = PointToClient(screenPt);

            Native.TrackOrRestoreFocus();
            if (isTouch)
                Native.SetCursorPos(Native.LastCanvasCursor.X, Native.LastCanvasCursor.Y);
            if (BeforeOrbitStart != null) BeforeOrbitStart();

            if (UseMiddleMouse)
            {
                _mmbDownSent = true;
                Native.SendMouseFlag(Native.MOUSEEVENTF_MIDDLEDOWN);
            }
            Invalidate();
        }

        private void MoveOrbit(Point screenPt)
        {
            if (!_orbiting) return;
            int dx = screenPt.X - _lastPt.X;
            int dy = screenPt.Y - _lastPt.Y;
            _lastPt = screenPt;
            _dotPos = PointToClient(screenPt);

            if (dx != 0 || dy != 0)
            {
                _accX += dx * OrbitScale;
                _accY += dy * OrbitScale;
                int mx = (int)Math.Truncate(_accX);
                int my = (int)Math.Truncate(_accY);
                if (mx != 0 || my != 0)
                {
                    _accX -= mx;
                    _accY -= my;
                    Native.SendMouseMove(mx, my);
                }
            }
            Invalidate();
        }

        private void StopOrbit(bool isTouch)
        {
            if (!_orbiting) return;
            _orbiting = false;
            _accX = 0;
            _accY = 0;
            if (_mmbDownSent)
            {
                _mmbDownSent = false;
                Native.SendMouseFlag(Native.MOUSEEVENTF_MIDDLEUP);
            }
            if (isTouch)
                Native.SetCursorPos(Native.LastCanvasCursor.X, Native.LastCanvasCursor.Y);
            _dotPos = new Point(Width / 2, Height / 2);
            Native.TrackOrRestoreFocus();
            Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case Native.WM_MOUSEACTIVATE:
                    m.Result = (IntPtr)Native.MA_NOACTIVATE;
                    return;
                case Native.WM_POINTERACTIVATE:
                    m.Result = (IntPtr)Native.PA_NOACTIVATE;
                    return;
                case Native.WM_POINTERDOWN:
                {
                    uint pid = (uint)(m.WParam.ToInt64() & 0xFFFF);
                    Native.POINTER_INFO pi;
                    if (Native.GetPointerInfo(pid, out pi))
                        StartOrbit(new Point(pi.ptPixelLocation.X, pi.ptPixelLocation.Y), pid, true);
                    m.Result = IntPtr.Zero;
                    return;
                }
                case Native.WM_POINTERUPDATE:
                {
                    uint pid = (uint)(m.WParam.ToInt64() & 0xFFFF);
                    if (_orbiting && pid == _activePid)
                    {
                        Native.POINTER_INFO pi;
                        if (Native.GetPointerInfo(pid, out pi))
                            MoveOrbit(new Point(pi.ptPixelLocation.X, pi.ptPixelLocation.Y));
                    }
                    m.Result = IntPtr.Zero;
                    return;
                }
                case Native.WM_POINTERUP:
                case Native.WM_POINTERCAPTURECHANGED:
                {
                    uint pid = (uint)(m.WParam.ToInt64() & 0xFFFF);
                    if (_orbiting && pid == _activePid)
                        StopOrbit(true);
                    m.Result = IntPtr.Zero;
                    return;
                }
            }
            base.WndProc(ref m);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (Native.IsTouchPromotedMouse())
            {
                Native.SetCursorPos(Native.LastCanvasCursor.X, Native.LastCanvasCursor.Y);
                return;
            }
            StartOrbit(Cursor.Position, 0, false);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (Native.IsTouchPromotedMouse()) return;
            MoveOrbit(Cursor.Position);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (Native.IsTouchPromotedMouse())
            {
                Native.SetCursorPos(Native.LastCanvasCursor.X, Native.LastCanvasCursor.Y);
                return;
            }
            StopOrbit(false);
        }
    }

    public class OrbitDropdownForm : Form
    {
        public TouchSlider SliderSens;
        public TouchSlider SliderOpac;

        public OrbitDropdownForm(int w, int h, Action<double> onSens, Action<double> onOpac)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.FromArgb(24, 28, 38);
            Opacity = 0.92;
            TopMost = true;
            ShowInTaskbar = false;

            var panel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(4),
                BackColor = Color.FromArgb(24, 28, 38)
            };

            SliderSens = new TouchSlider(w, h)
            {
                MinValue = 0.30,
                MaxValue = 3.00,
                Step = 0.05,
                Value = 1.45,
                LabelPrefix = "ORBIT: ",
                LabelSuffix = "x",
                FillColor = Color.FromArgb(40, 155, 155)
            };
            SliderSens.OnValueChanged = onSens;

            SliderOpac = new TouchSlider(w, h)
            {
                MinValue = 0.25,
                MaxValue = 1.00,
                Step = 0.05,
                Value = 0.88,
                LabelPrefix = "OPAC: ",
                AsPercent = true,
                FillColor = Color.FromArgb(95, 110, 175)
            };
            SliderOpac.OnValueChanged = onOpac;

            panel.Controls.Add(SliderSens);
            panel.Controls.Add(SliderOpac);
            Controls.Add(panel);

            Size = panel.GetPreferredSize(Size.Empty);
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= Native.WS_EX_NOACTIVATE | Native.WS_EX_TOOLWINDOW | Native.WS_EX_TOPMOST;
                return cp;
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            Native.TrackOrRestoreFocus();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_MOUSEACTIVATE) { m.Result = (IntPtr)Native.MA_NOACTIVATE; return; }
            if (m.Msg == Native.WM_POINTERACTIVATE) { m.Result = (IntPtr)Native.PA_NOACTIVATE; return; }
            base.WndProc(ref m);
        }
    }

    public class OrbitForm : Form
    {
        public OrbitCircleControl Circle;
        public OrbitDropdownForm DropForm;
        public bool DropOpen = false;

        private TouchActionButton _btnMode;
        private TouchActionButton _btnDrop;
        private Action _onZOrderNeeded;

        public OrbitForm(int circleSize, int btnH, Action beforeOrbitStart, Action onZOrderNeeded)
        {
            _onZOrderNeeded = onZOrderNeeded;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.FromArgb(24, 28, 38);
            Opacity = 0.88;
            TopMost = true;
            ShowInTaskbar = false;

            int gap = 3;
            int wMode = (int)Math.Round(circleSize * 0.34);
            int wMove = (int)Math.Round(circleSize * 0.38);
            int wDrop = circleSize - wMode - wMove - gap * 2;
            int totalH = circleSize + btnH + 6;
            Size = new Size(circleSize, totalH);

            Circle = new OrbitCircleControl(circleSize);
            Circle.Location = new Point(0, 0);
            Circle.BeforeOrbitStart = beforeOrbitStart;

            _btnMode = new TouchActionButton("MMB", Color.FromArgb(40, 130, 130), Color.FromArgb(55, 175, 175), wMode, btnH);
            _btnMode.Location = new Point(0, circleSize + 4);
            _btnMode.OnTap = () =>
            {
                Circle.CancelOrbit();
                Circle.UseMiddleMouse = !Circle.UseMiddleMouse;
                _btnMode.SetHighlight(Circle.UseMiddleMouse, Circle.UseMiddleMouse ? "MMB" : "LOOK");
            };
            _btnMode.SetHighlight(true, "MMB");

            var btnMove = new TouchActionButton("MOVE", Color.FromArgb(50, 52, 65), Color.FromArgb(85, 90, 110), wMove, btnH);
            btnMove.RestoreCanvasOnTouch = false;
            btnMove.Location = new Point(wMode + gap, circleSize + 4);
            btnMove.OnDragDelta = (d) =>
            {
                Location = new Point(Location.X + d.X, Location.Y + d.Y);
                if (DropOpen) PositionDropdown();
            };

            _btnDrop = new TouchActionButton("▲", Color.FromArgb(55, 58, 72), Color.FromArgb(90, 95, 120), wDrop, btnH);
            _btnDrop.RestoreCanvasOnTouch = false;
            _btnDrop.Location = new Point(wMode + gap + wMove + gap, circleSize + 4);
            _btnDrop.OnTap = ToggleDrop;

            Controls.Add(Circle);
            Controls.Add(_btnMode);
            Controls.Add(btnMove);
            Controls.Add(_btnDrop);

            using (var gp = new GraphicsPath())
            {
                gp.AddEllipse(0, 0, circleSize, circleSize);
                gp.AddRectangle(new Rectangle(0, circleSize + 2, circleSize, btnH + 4));
                this.Region = new Region(gp);
            }

            DropForm = new OrbitDropdownForm(
                Math.Max(circleSize, 136), btnH + 4,
                (val) => { Circle.OrbitScale = val; },
                (op) =>
                {
                    Opacity = op;
                    DropForm.Opacity = op;
                });

            Rectangle scr = Screen.PrimaryScreen.Bounds;
            Location = new Point(scr.Right - Width - 20, scr.Bottom - Height - 20);
            UpdateDropArrow();
        }

        public void SetMasterOpacity(double op)
        {
            Opacity = op;
            DropForm.Opacity = op;
            DropForm.SliderOpac.SetValueSilent(op);
        }

        private bool ShouldOpenAbove()
        {
            Rectangle scr = Screen.PrimaryScreen.Bounds;
            return (Bottom + DropForm.Height + 4) > scr.Bottom;
        }

        private void UpdateDropArrow()
        {
            bool openAbove = ShouldOpenAbove();
            string arrow = openAbove
                ? (DropOpen ? "\u25BC" : "\u25B2")
                : (DropOpen ? "\u25B2" : "\u25BC");
            _btnDrop.SetHighlight(DropOpen, arrow);
        }

        private void PositionDropdown()
        {
            Rectangle scr = Screen.PrimaryScreen.Bounds;
            int x = Left + (Width - DropForm.Width) / 2;
            int y = ShouldOpenAbove() ? (Top - DropForm.Height - 2) : (Bottom + 2);

            if (x < scr.Left) x = scr.Left;
            if (y < scr.Top) y = scr.Top;
            if (x + DropForm.Width > scr.Right) x = scr.Right - DropForm.Width;
            if (y + DropForm.Height > scr.Bottom) y = scr.Bottom - DropForm.Height;

            DropForm.Location = new Point(x, y);
            UpdateDropArrow();
        }

        public void ToggleDrop()
        {
            DropOpen = !DropOpen;
            if (DropOpen)
            {
                PositionDropdown();
                DropForm.Show();
                if (_onZOrderNeeded != null) _onZOrderNeeded();
            }
            else
            {
                DropForm.Hide();
                UpdateDropArrow();
            }
            Native.TrackOrRestoreFocus();
        }

        public void HideAll()
        {
            Circle.CancelOrbit();
            if (DropOpen)
            {
                DropOpen = false;
                DropForm.Hide();
                UpdateDropArrow();
            }
            Hide();
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= Native.WS_EX_NOACTIVATE | Native.WS_EX_TOOLWINDOW | Native.WS_EX_TOPMOST;
                return cp;
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            Native.TrackOrRestoreFocus();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Circle.CancelOrbit();
            DropForm.Close();
            base.OnFormClosing(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_MOUSEACTIVATE) { m.Result = (IntPtr)Native.MA_NOACTIVATE; return; }
            if (m.Msg == Native.WM_POINTERACTIVATE) { m.Result = (IntPtr)Native.PA_NOACTIVATE; return; }
            base.WndProc(ref m);
        }
    }

    public class DropdownForm : Form
    {
        public TouchSlider SliderSens;
        public TouchSlider SliderOpac;

        private FlowLayoutPanel _mainPanel;
        private FlowLayoutPanel _catPaint;
        private FlowLayoutPanel _catAction;
        private FlowLayoutPanel _catSpec;

        private TouchActionButton _tabPaint;
        private TouchActionButton _tabAction;
        private TouchActionButton _tabSpec;
        private Action _onSizeChanged;

        private TouchActionButton MakeKeyBtn(string label, Color normal, Color active, int w, int h,
            Action<ushort> onPress, Action<ushort> onRelease, ushort vk, Action extraTap = null)
        {
            var b = new TouchActionButton(label, normal, active, w, h);
            b.OnPress = () => onPress(vk);
            b.OnRelease = () => onRelease(vk);
            if (extraTap != null) b.OnTap = extraTap;
            return b;
        }

        private FlowLayoutPanel MakeRow(Control a, Control b)
        {
            var row = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, Margin = new Padding(0) };
            row.Controls.Add(a);
            row.Controls.Add(b);
            return row;
        }

        public DropdownForm(int btnW, int btnH, Action<double> onSensChanged, Action<double> onOpacChanged,
            Action<ushort> onKeyDown, Action<ushort> onKeyUp, Action onOpenChatKeyboard,
            Action onSizeChanged, Action onExit)
        {
            _onSizeChanged = onSizeChanged;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.FromArgb(24, 24, 30);
            Opacity = 0.92;
            TopMost = true;
            ShowInTaskbar = false;

            int fullW = btnW * 2 + 4;
            int tabW = (fullW - 8) / 3;
            int tabH = Math.Max(22, btnH - 6);

            _mainPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(4),
                BackColor = Color.FromArgb(24, 24, 30)
            };

            SliderSens = new TouchSlider(fullW, btnH + 2)
            {
                MinValue = 0.20,
                MaxValue = 2.00,
                Step = 0.05,
                Value = 0.80,
                LabelPrefix = "SENS: ",
                LabelSuffix = "x"
            };
            SliderSens.OnValueChanged = onSensChanged;

            SliderOpac = new TouchSlider(fullW, btnH + 2)
            {
                MinValue = 0.25,
                MaxValue = 1.00,
                Step = 0.05,
                Value = 0.92,
                LabelPrefix = "OPAC: ",
                AsPercent = true,
                FillColor = Color.FromArgb(95, 110, 175)
            };
            SliderOpac.OnValueChanged = onOpacChanged;

            var favRow1 = MakeRow(
                MakeKeyBtn("CLONE (Q)", Color.FromArgb(85, 65, 115), Color.FromArgb(145, 95, 220), btnW, btnH, onKeyDown, onKeyUp, 0x51),
                MakeKeyBtn("CLR CLN (X)", Color.FromArgb(105, 60, 75), Color.FromArgb(185, 80, 110), btnW, btnH, onKeyDown, onKeyUp, 0x58)
            );
            var favRow2 = MakeRow(
                MakeKeyBtn("LIKE (G)", Color.FromArgb(55, 95, 75), Color.FromArgb(75, 165, 115), btnW, btnH, onKeyDown, onKeyUp, 0x47),
                MakeKeyBtn("USE (E)", Color.FromArgb(60, 85, 125), Color.FromArgb(80, 145, 220), btnW, btnH, onKeyDown, onKeyUp, 0x45)
            );

            var tabRow = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, Margin = new Padding(0, 3, 0, 2) };
            _tabPaint = new TouchActionButton("PAINT", Color.FromArgb(48, 48, 60), Color.FromArgb(40, 125, 200), tabW, tabH);
            _tabPaint.RestoreCanvasOnTouch = false;
            _tabPaint.OnTap = () => SelectCategory(0);

            _tabAction = new TouchActionButton("ACTION", Color.FromArgb(48, 48, 60), Color.FromArgb(40, 125, 200), tabW, tabH);
            _tabAction.RestoreCanvasOnTouch = false;
            _tabAction.OnTap = () => SelectCategory(1);

            _tabSpec = new TouchActionButton("SPEC", Color.FromArgb(48, 48, 60), Color.FromArgb(40, 125, 200), tabW, tabH);
            _tabSpec.RestoreCanvasOnTouch = false;
            _tabSpec.OnTap = () => SelectCategory(2);

            tabRow.Controls.Add(_tabPaint);
            tabRow.Controls.Add(_tabAction);
            tabRow.Controls.Add(_tabSpec);

            _catPaint = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, Margin = new Padding(0) };
            _catPaint.Controls.Add(MakeRow(
                MakeKeyBtn("POSE (R)", Color.FromArgb(75, 65, 105), Color.FromArgb(135, 95, 205), btnW, btnH, onKeyDown, onKeyUp, 0x52),
                MakeKeyBtn("SHADOW (V)", Color.FromArgb(65, 70, 85), Color.FromArgb(105, 115, 145), btnW, btnH, onKeyDown, onKeyUp, 0x56)
            ));
            _catPaint.Controls.Add(MakeRow(
                MakeKeyBtn("NAMES (2)", Color.FromArgb(60, 75, 95), Color.FromArgb(85, 125, 175), btnW, btnH, onKeyDown, onKeyUp, 0x32),
                MakeKeyBtn("X-RAY (3)", Color.FromArgb(60, 85, 95), Color.FromArgb(80, 150, 170), btnW, btnH, onKeyDown, onKeyUp, 0x33)
            ));
            _catPaint.Controls.Add(MakeRow(
                MakeKeyBtn("DETACH", Color.FromArgb(95, 75, 50), Color.FromArgb(180, 130, 55), btnW, btnH, onKeyDown, onKeyUp, 0x10),
                MakeKeyBtn("ESC", Color.FromArgb(65, 65, 75), Color.FromArgb(110, 110, 130), btnW, btnH, onKeyDown, onKeyUp, 0x1B)
            ));

            _catAction = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, Margin = new Padding(0), Visible = false };
            _catAction.Controls.Add(MakeRow(
                MakeKeyBtn("TAUNT (1)", Color.FromArgb(95, 75, 50), Color.FromArgb(185, 130, 55), btnW, btnH, onKeyDown, onKeyUp, 0x31),
                MakeKeyBtn("CHAT (T)", Color.FromArgb(45, 95, 125), Color.FromArgb(60, 155, 215), btnW, btnH, onKeyDown, onKeyUp, 0x54, onOpenChatKeyboard)
            ));
            _catAction.Controls.Add(MakeRow(
                MakeKeyBtn("MENU (Tab)", Color.FromArgb(65, 65, 80), Color.FromArgb(105, 105, 140), btnW, btnH, onKeyDown, onKeyUp, 0x09),
                MakeKeyBtn("CROUCH", Color.FromArgb(65, 75, 85), Color.FromArgb(105, 125, 145), btnW, btnH, onKeyDown, onKeyUp, 0x11)
            ));
            _catAction.Controls.Add(MakeRow(
                MakeKeyBtn("JUMP", Color.FromArgb(65, 90, 75), Color.FromArgb(90, 160, 115), btnW, btnH, onKeyDown, onKeyUp, 0x20),
                MakeKeyBtn("ESC", Color.FromArgb(65, 65, 75), Color.FromArgb(110, 110, 130), btnW, btnH, onKeyDown, onKeyUp, 0x1B)
            ));

            _catSpec = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, Margin = new Padding(0), Visible = false };
            _catSpec.Controls.Add(MakeRow(
                MakeKeyBtn("FREE CAM (5)", Color.FromArgb(55, 85, 110), Color.FromArgb(75, 150, 210), btnW, btnH, onKeyDown, onKeyUp, 0x35),
                MakeKeyBtn("CAM (4)", Color.FromArgb(60, 75, 105), Color.FromArgb(90, 130, 195), btnW, btnH, onKeyDown, onKeyUp, 0x34)
            ));
            _catSpec.Controls.Add(MakeRow(
                MakeKeyBtn("PREV (Q)", Color.FromArgb(75, 65, 105), Color.FromArgb(135, 95, 205), btnW, btnH, onKeyDown, onKeyUp, 0x51),
                MakeKeyBtn("NEXT (E)", Color.FromArgb(75, 65, 105), Color.FromArgb(135, 95, 205), btnW, btnH, onKeyDown, onKeyUp, 0x45)
            ));
            _catSpec.Controls.Add(MakeRow(
                MakeKeyBtn("UP (Spc)", Color.FromArgb(60, 85, 85), Color.FromArgb(80, 160, 160), btnW, btnH, onKeyDown, onKeyUp, 0x20),
                MakeKeyBtn("DOWN (Ctrl)", Color.FromArgb(60, 85, 85), Color.FromArgb(80, 160, 160), btnW, btnH, onKeyDown, onKeyUp, 0x11)
            ));

            var btnExit = new TouchActionButton("EXIT", Color.FromArgb(130, 45, 45), Color.FromArgb(195, 50, 50), fullW, btnH - 4);
            btnExit.RestoreCanvasOnTouch = false;
            btnExit.OnTap = onExit;

            var lblCredit = new Label
            {
                Text = "by SprtnDio",
                ForeColor = Color.FromArgb(135, 142, 165),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 6.8f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter,
                Width = fullW,
                Height = Math.Max(14, btnH / 2),
                Margin = new Padding(2, 1, 2, 0)
            };

            _mainPanel.Controls.Add(SliderSens);
            _mainPanel.Controls.Add(SliderOpac);
            _mainPanel.Controls.Add(favRow1);
            _mainPanel.Controls.Add(favRow2);
            _mainPanel.Controls.Add(tabRow);
            _mainPanel.Controls.Add(_catPaint);
            _mainPanel.Controls.Add(_catAction);
            _mainPanel.Controls.Add(_catSpec);
            _mainPanel.Controls.Add(btnExit);
            _mainPanel.Controls.Add(lblCredit);
            Controls.Add(_mainPanel);

            SelectCategory(0);
        }

        private void SelectCategory(int idx)
        {
            SuspendLayout();
            _catPaint.Visible = (idx == 0);
            _catAction.Visible = (idx == 1);
            _catSpec.Visible = (idx == 2);

            _tabPaint.SetHighlight(idx == 0);
            _tabAction.SetHighlight(idx == 1);
            _tabSpec.SetHighlight(idx == 2);

            _mainPanel.PerformLayout();
            Size = _mainPanel.GetPreferredSize(Size.Empty);
            ResumeLayout(true);
            Invalidate(true);
            Update();

            if (_onSizeChanged != null) _onSizeChanged();
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= Native.WS_EX_NOACTIVATE | Native.WS_EX_TOOLWINDOW | Native.WS_EX_TOPMOST;
                return cp;
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            Native.TrackOrRestoreFocus();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_MOUSEACTIVATE) { m.Result = (IntPtr)Native.MA_NOACTIVATE; return; }
            if (m.Msg == Native.WM_POINTERACTIVATE) { m.Result = (IntPtr)Native.PA_NOACTIVATE; return; }
            base.WndProc(ref m);
        }
    }

    public class ToolbarForm : Form
    {
        private TrackpadSurface _pad;
        private OrbitForm _orbitForm;
        private KeyboardForm _kbForm;
        private DropdownForm _dropdown;
        private FlowLayoutPanel _panel;
        private Timer _syncTimer;

        private bool _padActive = false;
        private bool _orbitOpen = false;
        private bool _kbOpen = false;
        private bool _dropOpen = false;
        private int _dockIdx = 0; // 0: Top, 1: Left, 2: Bottom, 3: Right

        private TouchActionButton _btnToggle;
        private TouchActionButton _btnOrbit;
        private TouchActionButton _btnDrop;

        private readonly Dictionary<ushort, Timer> _keyTimers = new Dictionary<ushort, Timer>();
        private readonly Dictionary<ushort, int> _keyDownTicks = new Dictionary<ushort, int>();

        private int S(int px)
        {
            using (Graphics g = CreateGraphics())
            {
                return (int)Math.Round(px * (g.DpiX / 96.0));
            }
        }

        public ToolbarForm()
        {
            _pad = new TrackpadSurface();

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.FromArgb(24, 24, 30);
            Opacity = 0.92;
            TopMost = true;
            ShowInTaskbar = false;

            int bw = S(54);
            int bh = S(32);

            _panel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(2),
                BackColor = Color.FromArgb(24, 24, 30)
            };

            var btnDrag = new TouchActionButton("≡", Color.FromArgb(45, 45, 55), Color.FromArgb(80, 80, 100), bw, bh);
            btnDrag.RestoreCanvasOnTouch = false;
            btnDrag.OnDragDelta = (d) =>
            {
                Location = new Point(Location.X + d.X, Location.Y + d.Y);
                if (_dropOpen) PositionDropdown();
            };

            _btnToggle = new TouchActionButton("PAD OFF", Color.FromArgb(70, 70, 82), Color.FromArgb(40, 160, 90), bw, bh);
            _btnToggle.OnTap = TogglePad;

            var btnPaint = new TouchActionButton("PAINT (F)", Color.FromArgb(55, 85, 140), Color.FromArgb(30, 140, 230), bw, bh);
            btnPaint.OnPress = () => PressKeyWithMinHold(0x46);
            btnPaint.OnRelease = () => ReleaseKeyWithMinHold(0x46, 95);

            var btnPicker = new TouchActionButton("PICKER", Color.FromArgb(100, 85, 45), Color.FromArgb(210, 165, 35), bw, bh);
            btnPicker.OnPress = () => PressKeyWithMinHold(0x20);
            btnPicker.OnRelease = () => ReleaseKeyWithMinHold(0x20, 95);

            _btnOrbit = new TouchActionButton("ORBIT", Color.FromArgb(45, 90, 90), Color.FromArgb(40, 175, 170), bw, bh);
            _btnOrbit.RestoreCanvasOnTouch = false;
            _btnOrbit.OnTap = ToggleOrbit;

            var btnZoomIn = new TouchActionButton("ZOOM +", Color.FromArgb(55, 55, 65), Color.FromArgb(95, 95, 115), bw, bh);
            btnZoomIn.OnTap = () => Native.SendMouseFlag(Native.MOUSEEVENTF_WHEEL, 120);

            var btnZoomOut = new TouchActionButton("ZOOM -", Color.FromArgb(55, 55, 65), Color.FromArgb(95, 95, 115), bw, bh);
            btnZoomOut.OnTap = () => Native.SendMouseFlag(Native.MOUSEEVENTF_WHEEL, unchecked((uint)-120));

            var btnEdge = new TouchActionButton("EDGE", Color.FromArgb(60, 60, 74), Color.FromArgb(95, 95, 115), bw, bh);
            btnEdge.RestoreCanvasOnTouch = false;
            btnEdge.OnTap = CycleEdge;

            _btnDrop = new TouchActionButton("\u25BC", Color.FromArgb(55, 55, 70), Color.FromArgb(90, 90, 115), bw, bh);
            _btnDrop.RestoreCanvasOnTouch = false;
            _btnDrop.OnTap = ToggleDropdown;

            _panel.Controls.Add(btnDrag);
            _panel.Controls.Add(_btnToggle);
            _panel.Controls.Add(btnPaint);
            _panel.Controls.Add(btnPicker);
            _panel.Controls.Add(_btnOrbit);
            _panel.Controls.Add(btnZoomIn);
            _panel.Controls.Add(btnZoomOut);
            _panel.Controls.Add(btnEdge);
            _panel.Controls.Add(_btnDrop);
            Controls.Add(_panel);

            _orbitForm = new OrbitForm(S(142), S(24),
                () => { if (_padActive) _pad.UpdateCursorHole(Native.LastCanvasCursor, true); },
                MaintainZOrder);

            _kbForm = new KeyboardForm(S(38), S(30), CloseKeyboard);

            _dropdown = new DropdownForm(
                S(80), S(30),
                (val) => { _pad.Sensitivity = val; },
                ApplyGlobalOpacity,
                (vk) => PressKeyWithMinHold(vk),
                (vk) => ReleaseKeyWithMinHold(vk, 95),
                OpenKeyboard,
                () => { if (_dropOpen) PositionDropdown(); },
                Close
            );

            ApplyEdgePosition();

            _syncTimer = new Timer { Interval = 25 };
            _syncTimer.Tick += (s, e) =>
            {
                Native.TrackOrRestoreFocus();
                Point cp = Cursor.Position;
                bool overUi = Bounds.Contains(cp)
                    || (_dropOpen && _dropdown.Bounds.Contains(cp))
                    || (_orbitOpen && (_orbitForm.Bounds.Contains(cp) || (_orbitForm.DropOpen && _orbitForm.DropForm.Bounds.Contains(cp))))
                    || (_kbOpen && _kbForm.Bounds.Contains(cp));
                if (!overUi)
                    Native.LastCanvasCursor = cp;

                if (_padActive) _pad.SyncCursorHole();
            };
            _syncTimer.Start();

            Native.RegisterHotKey(Handle, 1, 0, (uint)Keys.F8);
        }

        private void ApplyGlobalOpacity(double op)
        {
            Opacity = op;
            _dropdown.Opacity = op;
            _kbForm.Opacity = op;
            _orbitForm.SetMasterOpacity(op);
        }

        private void OpenKeyboard()
        {
            if (!_kbOpen)
            {
                _kbOpen = true;
                _kbForm.Show();
                MaintainZOrder();
            }
            Native.TrackOrRestoreFocus();
        }

        private void CloseKeyboard()
        {
            if (_kbOpen)
            {
                _kbOpen = false;
                _kbForm.Hide();
            }
            Native.TrackOrRestoreFocus();
        }

        private void PressKeyWithMinHold(ushort vk)
        {
            Timer t;
            if (_keyTimers.TryGetValue(vk, out t))
                t.Stop();

            _keyDownTicks[vk] = Environment.TickCount;
            Native.TrackOrRestoreFocus();
            Native.SendKey(vk, true);
        }

        private void ReleaseKeyWithMinHold(ushort vk, int minMs)
        {
            int downTick;
            int elapsed = _keyDownTicks.TryGetValue(vk, out downTick)
                ? unchecked(Environment.TickCount - downTick)
                : minMs;

            if (elapsed >= minMs)
            {
                Native.SendKey(vk, false);
                return;
            }

            Timer t;
            if (!_keyTimers.TryGetValue(vk, out t))
            {
                t = new Timer();
                ushort capturedVk = vk;
                t.Tick += (s, e) =>
                {
                    t.Stop();
                    Native.SendKey(capturedVk, false);
                };
                _keyTimers[vk] = t;
            }
            t.Stop();
            t.Interval = Math.Max(15, minMs - elapsed);
            t.Start();
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= Native.WS_EX_NOACTIVATE | Native.WS_EX_TOOLWINDOW | Native.WS_EX_TOPMOST;
                return cp;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyEdgePosition();
            Native.TrackOrRestoreFocus();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            Native.TrackOrRestoreFocus();
        }

        private void MaintainZOrder()
        {
            if (_padActive)
                Native.SetWindowPos(_pad.Handle, Native.HWND_TOPMOST, 0, 0, 0, 0,
                    Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
            if (_orbitOpen)
            {
                Native.SetWindowPos(_orbitForm.Handle, Native.HWND_TOPMOST, 0, 0, 0, 0,
                    Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
                if (_orbitForm.DropOpen)
                    Native.SetWindowPos(_orbitForm.DropForm.Handle, Native.HWND_TOPMOST, 0, 0, 0, 0,
                        Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
            }
            Native.SetWindowPos(Handle, Native.HWND_TOPMOST, 0, 0, 0, 0,
                Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
            if (_dropOpen)
                Native.SetWindowPos(_dropdown.Handle, Native.HWND_TOPMOST, 0, 0, 0, 0,
                    Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
            if (_kbOpen)
                Native.SetWindowPos(_kbForm.Handle, Native.HWND_TOPMOST, 0, 0, 0, 0,
                    Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
        }

        private void UpdateDropArrow()
        {
            string arrow = "\u25BC";
            switch (_dockIdx)
            {
                case 0: arrow = _dropOpen ? "\u25B2" : "\u25BC"; break; // Top: ▲ / ▼
                case 1: arrow = _dropOpen ? "\u25C0" : "\u25B6"; break; // Left: ◀ / ▶
                case 2: arrow = _dropOpen ? "\u25BC" : "\u25B2"; break; // Bottom: ▼ / ▲
                case 3: arrow = _dropOpen ? "\u25B6" : "\u25C0"; break; // Right: ▶ / ◀
            }
            _btnDrop.SetHighlight(_dropOpen, arrow);
        }

        private void CycleEdge()
        {
            _dockIdx = (_dockIdx + 1) % 4;
            ApplyEdgePosition();
        }

        private void ApplyEdgePosition()
        {
            bool horizontal = (_dockIdx == 0 || _dockIdx == 2);
            SuspendLayout();
            _panel.FlowDirection = horizontal ? FlowDirection.LeftToRight : FlowDirection.TopDown;
            _panel.PerformLayout();

            Size = _panel.GetPreferredSize(Size.Empty);

            Rectangle scr = Screen.PrimaryScreen.Bounds;
            switch (_dockIdx)
            {
                case 0:
                    Location = new Point(scr.Left + (scr.Width - Width) / 2, scr.Top);
                    break;
                case 1:
                    Location = new Point(scr.Left, scr.Top + (scr.Height - Height) / 2);
                    break;
                case 2:
                    Location = new Point(scr.Left + (scr.Width - Width) / 2, scr.Bottom - Height);
                    break;
                case 3:
                    Location = new Point(scr.Right - Width, scr.Top + (scr.Height - Height) / 2);
                    break;
            }

            ResumeLayout(true);
            Invalidate(true);
            Update();

            UpdateDropArrow();
            if (_dropOpen) PositionDropdown();
        }

        private void PositionDropdown()
        {
            Rectangle scr = Screen.PrimaryScreen.Bounds;
            int x = Left, y = Top;

            switch (_dockIdx)
            {
                case 0:
                    x = Left + (Width - _dropdown.Width) / 2;
                    y = Bottom + 2;
                    break;
                case 1:
                    x = Right + 2;
                    y = Top + (Height - _dropdown.Height) / 2;
                    break;
                case 2:
                    x = Left + (Width - _dropdown.Width) / 2;
                    y = Top - _dropdown.Height - 2;
                    break;
                case 3:
                    x = Left - _dropdown.Width - 2;
                    y = Top + (Height - _dropdown.Height) / 2;
                    break;
            }

            if (x < scr.Left) x = scr.Left;
            if (y < scr.Top) y = scr.Top;
            if (x + _dropdown.Width > scr.Right) x = scr.Right - _dropdown.Width;
            if (y + _dropdown.Height > scr.Bottom) y = scr.Bottom - _dropdown.Height;

            _dropdown.Location = new Point(x, y);
        }

        private void ToggleOrbit()
        {
            _orbitOpen = !_orbitOpen;
            if (_orbitOpen)
            {
                _orbitForm.Show();
                _btnOrbit.SetHighlight(true);
                MaintainZOrder();
            }
            else
            {
                _orbitForm.HideAll();
                _btnOrbit.SetHighlight(false);
            }
            Native.TrackOrRestoreFocus();
        }

        private void ToggleDropdown()
        {
            _dropOpen = !_dropOpen;
            if (_dropOpen)
            {
                PositionDropdown();
                _dropdown.Show();
                MaintainZOrder();
            }
            else
            {
                _dropdown.Hide();
            }
            UpdateDropArrow();
            Native.TrackOrRestoreFocus();
        }

        private void TogglePad()
        {
            _padActive = !_padActive;
            if (_padActive)
            {
                _pad.Bounds = Screen.PrimaryScreen.Bounds;
                _pad.Show();
                _pad.UpdateCursorHole(Native.LastCanvasCursor, true);
                MaintainZOrder();
                _btnToggle.SetHighlight(true, "PAD ON");
            }
            else
            {
                _pad.CancelDrag();
                _pad.Hide();
                _btnToggle.SetHighlight(false, "PAD OFF");
            }
            Native.TrackOrRestoreFocus();
        }

        private void ReleaseAllTimers()
        {
            foreach (var kv in _keyTimers)
            {
                if (kv.Value.Enabled)
                {
                    kv.Value.Stop();
                    Native.SendKey(kv.Key, false);
                }
                kv.Value.Dispose();
            }
            _keyTimers.Clear();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_MOUSEACTIVATE) { m.Result = (IntPtr)Native.MA_NOACTIVATE; return; }
            if (m.Msg == Native.WM_POINTERACTIVATE) { m.Result = (IntPtr)Native.PA_NOACTIVATE; return; }
            if (m.Msg == Native.WM_HOTKEY && m.WParam.ToInt32() == 1)
            {
                TogglePad();
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _syncTimer.Stop();
            ReleaseAllTimers();
            Native.UnregisterHotKey(Handle, 1);
            _orbitForm.Close();
            _kbForm.Close();
            _pad.CancelDrag();
            _dropdown.Close();
            _pad.Close();
            base.OnFormClosing(e);
        }
    }
}