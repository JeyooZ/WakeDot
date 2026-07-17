using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AntiLock
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new TrayApp());
        }
    }

    /// <summary>
    /// 托盘应用：无主窗口，仅在通知区域显示图标。
    /// 右键菜单可勾选「防锁屏」——开启后每 60 秒注入一次 F15 按键，
    /// 重置 Windows 空闲计时器，从而绕过 GPO 强制的屏保/锁屏策略。
    /// </summary>
    internal sealed class TrayApp : ApplicationContext
    {
        // ---- SendInput 声明 ----
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type;
            public INPUTUNION u;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct INPUTUNION
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
            [FieldOffset(0)] public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        private const uint INPUT_KEYBOARD = 1;
        private const ushort VK_F15 = 0x7E;        // F15：几乎不被任何程序绑定，按下对人无感
        private const uint KEYEVENTF_KEYUP = 0x0002;

        // ---- 状态 ----
        private readonly NotifyIcon _notify;
        private readonly ToolStripMenuItem _toggleItem;
        private readonly Timer _timer;
        private bool _enabled;

        public TrayApp()
        {
            // 菜单项：一个勾选项 + 退出
            _toggleItem = new ToolStripMenuItem("防锁屏");
            _toggleItem.Click += (s, e) => SetEnabled(!_enabled);

            var exitItem = new ToolStripMenuItem("退出");
            exitItem.Click += (s, e) =>
            {
                _notify.Visible = false;
                Application.Exit();
            };

            var menu = new ContextMenuStrip();
            menu.Items.Add(_toggleItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(exitItem);

            _notify = new NotifyIcon
            {
                Icon = MakeIcon(false),
                Text = "防锁屏",
                ContextMenuStrip = menu,
                Visible = true
            };
            _notify.DoubleClick += (s, e) => SetEnabled(!_enabled);

            _timer = new Timer { Interval = 60000 }; // 60 秒
            _timer.Tick += (s, e) => SendF15();

            // 默认关闭状态
            SetEnabled(false);
        }

        private void SetEnabled(bool value)
        {
            _enabled = value;
            _toggleItem.Checked = value;
            _notify.Icon = MakeIcon(value);
            _notify.Text = value ? "防锁屏：已开启" : "防锁屏：已关闭";

            if (value)
            {
                SendF15();   // 立即重置一次空闲计时
                _timer.Start();
            }
            else
            {
                _timer.Stop();
            }
        }

        /// <summary>注入一次 F15 按下 + 抬起，重置系统空闲计时器。</summary>
        private void SendF15()
        {
            var inputs = new INPUT[2];
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].u.ki.wVk = VK_F15;
            inputs[0].u.ki.dwFlags = 0;

            inputs[1].type = INPUT_KEYBOARD;
            inputs[1].u.ki.wVk = VK_F15;
            inputs[1].u.ki.dwFlags = KEYEVENTF_KEYUP;

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        /// <summary>运行时绘制一个 16x16 图标：开启=绿圆，关闭=灰圆。</summary>
        private static Icon MakeIcon(bool on)
        {
            using (var bmp = new Bitmap(16, 16))
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var brush = new SolidBrush(on ? Color.LimeGreen : Color.Gray))
                using (var pen = new Pen(Color.White, 1f))
                {
                    g.FillEllipse(brush, 2, 2, 12, 12);
                    g.DrawEllipse(pen, 2, 2, 12, 12);
                }
                return Icon.FromHandle(bmp.GetHicon());
            }
        }
    }
}
