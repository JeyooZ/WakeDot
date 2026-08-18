using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("WakeDot")]
[assembly: AssemblyDescription("A tiny Windows keep-awake tray utility")]
[assembly: AssemblyProduct("WakeDot")]
[assembly: AssemblyCompany("JeyooZ")]

namespace WakeDot
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // 单实例保护：若已有实例在运行，直接退出，避免托盘堆出多个相同图标、重复注入 F15。
            bool createdNew;
            using (var mutex = new System.Threading.Mutex(true, "Local\\WakeDot_SingleInstance", out createdNew))
            {
                if (!createdNew)
                    return;

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new TrayApp());
            }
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

        // 释放 GetHicon 产生的非托管 HICON，避免 GDI 句柄泄漏。
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr handle);

        // ---- 状态 ----
        private readonly NotifyIcon _notify;
        private readonly ToolStripMenuItem _toggleItem;
        private readonly ToolStripMenuItem _autostartItem;
        private readonly Timer _timer;
        private bool _enabled;

        // 只有两态（开/关）的图标，进程生命周期内复用，避免每次切换都泄漏一个 HICON。
        private Icon _iconOn, _iconOff;

        // 开机自启：写入当前用户的注册表 Run 键，无需管理员权限。
        private const string AutostartKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string AutostartValueName = "WakeDot";
        private const string LegacyAutostartValueName = "AntiLock";

        // 「防锁屏」开关状态持久化：单独的设置键，重启后恢复上次状态。
        private const string SettingsKeyPath = @"Software\WakeDot";
        private const string LegacySettingsKeyPath = @"Software\AntiLock";
        private const string EnabledValueName = "Enabled";

        public TrayApp()
        {
            // 从旧名称 AntiLock 一次性迁移用户状态和开机启动项，升级后无需重新设置。
            MigrateLegacyConfiguration();

            // 菜单项：勾选项「防锁屏」+ 勾选项「开机自启」+ 退出
            _toggleItem = new ToolStripMenuItem("防锁屏");
            _toggleItem.Click += (s, e) => SetEnabled(!_enabled);

            _autostartItem = new ToolStripMenuItem("开机自启");
            _autostartItem.Checked = IsAutostartEnabled();
            _autostartItem.Click += (s, e) => SetAutostart(!_autostartItem.Checked);

            var exitItem = new ToolStripMenuItem("退出");
            exitItem.Click += (s, e) =>
            {
                _notify.Visible = false;
                DisposeIcons();
                Application.Exit();
            };

            var menu = new ContextMenuStrip();
            menu.Items.Add(_toggleItem);
            menu.Items.Add(_autostartItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(exitItem);

            _notify = new NotifyIcon
            {
                Icon = GetIcon(false),
                Text = "WakeDot",
                ContextMenuStrip = menu,
                Visible = true
            };
            _notify.DoubleClick += (s, e) => SetEnabled(!_enabled);

            _timer = new Timer { Interval = 60000 }; // 60 秒
            _timer.Tick += (s, e) => SendF15();

            // 恢复上次的「防锁屏」开关状态（配合开机自启，实现开机即生效）。
            SetEnabled(LoadEnabled());
        }

        private void SetEnabled(bool value)
        {
            _enabled = value;
            _toggleItem.Checked = value;
            _notify.Icon = GetIcon(value);
            _notify.Text = value ? "WakeDot：防锁屏已开启" : "WakeDot：防锁屏已暂停";
            SaveEnabled(value);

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

        /// <summary>读取上次保存的「防锁屏」开关状态，默认关闭。</summary>
        private static bool LoadEnabled()
        {
            using (var key = Registry.CurrentUser.OpenSubKey(SettingsKeyPath, writable: false))
            {
                return key != null && (key.GetValue(EnabledValueName) as int?) == 1;
            }
        }

        /// <summary>将旧版 AntiLock 的注册表设置迁移到 WakeDot，并清理旧名称。</summary>
        private static void MigrateLegacyConfiguration()
        {
            bool hasCurrentSettings;
            using (var currentKey = Registry.CurrentUser.OpenSubKey(SettingsKeyPath, writable: false))
            {
                hasCurrentSettings = currentKey != null;
            }

            if (!hasCurrentSettings)
            {
                using (var legacyKey = Registry.CurrentUser.OpenSubKey(LegacySettingsKeyPath, writable: false))
                {
                    if (legacyKey != null)
                    {
                        var enabled = legacyKey.GetValue(EnabledValueName);
                        if (enabled != null)
                        {
                            using (var currentKey = Registry.CurrentUser.CreateSubKey(SettingsKeyPath))
                            {
                                currentKey.SetValue(EnabledValueName, enabled, RegistryValueKind.DWord);
                            }
                        }
                    }
                }
            }

            Registry.CurrentUser.DeleteSubKey(LegacySettingsKeyPath, throwOnMissingSubKey: false);

            using (var runKey = Registry.CurrentUser.OpenSubKey(AutostartKeyPath, writable: true))
            {
                if (runKey != null && runKey.GetValue(LegacyAutostartValueName) != null)
                {
                    if (runKey.GetValue(AutostartValueName) == null)
                    {
                        var cmd = "\"" + Application.ExecutablePath + "\"";
                        runKey.SetValue(AutostartValueName, cmd, RegistryValueKind.String);
                    }
                    runKey.DeleteValue(LegacyAutostartValueName, throwOnMissingValue: false);
                }
            }
        }

        /// <summary>持久化「防锁屏」开关状态，供下次启动恢复。</summary>
        private static void SaveEnabled(bool value)
        {
            using (var key = Registry.CurrentUser.CreateSubKey(SettingsKeyPath))
            {
                key.SetValue(EnabledValueName, value ? 1 : 0, RegistryValueKind.DWord);
            }
        }

        /// <summary>读取注册表，判断当前是否已开启开机自启。</summary>
        private static bool IsAutostartEnabled()
        {
            using (var key = Registry.CurrentUser.OpenSubKey(AutostartKeyPath, writable: false))
            {
                return key != null && key.GetValue(AutostartValueName) != null;
            }
        }

        /// <summary>开启/关闭开机自启：写入或删除当前用户的 Run 键。</summary>
        private void SetAutostart(bool value)
        {
            if (value)
            {
                // 用引号包裹 exe 路径，避免含空格时被拆分。
                var cmd = "\"" + Application.ExecutablePath + "\"";
                using (var key = Registry.CurrentUser.CreateSubKey(AutostartKeyPath))
                {
                    key.SetValue(AutostartValueName, cmd, RegistryValueKind.String);
                }
            }
            else
            {
                using (var key = Registry.CurrentUser.OpenSubKey(AutostartKeyPath, writable: true))
                {
                    if (key != null)
                    {
                        key.DeleteValue(AutostartValueName, throwOnMissingValue: false);
                        key.DeleteValue(LegacyAutostartValueName, throwOnMissingValue: false);
                    }
                }
            }
            _autostartItem.Checked = value;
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

        /// <summary>按开关状态返回对应图标；两态各自只创建一次并复用，避免重复泄漏 HICON。</summary>
        private Icon GetIcon(bool on)
        {
            if (on)
            {
                if (_iconOn == null)
                    _iconOn = MakeIcon(true);
                return _iconOn;
            }
            if (_iconOff == null)
                _iconOff = MakeIcon(false);
            return _iconOff;
        }

        /// <summary>释放缓存的两个图标的非托管 HICON。</summary>
        private void DisposeIcons()
        {
            if (_iconOn != null) { DestroyIcon(_iconOn.Handle); _iconOn = null; }
            if (_iconOff != null) { DestroyIcon(_iconOff.Handle); _iconOff = null; }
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
