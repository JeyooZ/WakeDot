# No-lock

一个极简的 Windows 托盘小程序，防止电脑在无操作后自动锁屏 / 播放屏保。

专为「公司电脑、锁屏策略由 GPO 强制控制、无法修改系统设置」的场景设计——它不修改任何系统设置，只在后台周期性地注入一次无害输入来重置空闲计时器，**程序一关就完全恢复原状**。

## 为什么需要它

公司统一推送的组策略（GPO）会强制设置屏保超时和锁屏策略，普通用户没有权限关闭。当你阅读长文档、看监控面板、开视频会议时，频繁的自动锁屏很打断节奏。本程序通过重置 Windows 的「最后输入时间」来绕过这一策略。

## 工作原理

- Windows 根据空闲计时器（最后输入距今的时间）触发屏保 / 锁屏，GPO 控制的正是这个阈值
- 程序每 60 秒通过 `SendInput` 原生 API 注入一次 `F15` 按键（按下 + 抬起），重置该计时器
- `F15` 几乎不被任何软件绑定，注入对人完全无感，不会打断打字或看视频
- 之所以用 `SendInput` 而非 `SetThreadExecutionState`：后者只能防「休眠」，防不了 GPO 的「空闲锁屏」

> ⚠️ 这是一种绕过公司安全策略的工具。请在评估自身合规风险后自行决定是否使用，作者不对使用后果负责。

## 使用方法

1. 双击 `AntiLock.exe` 运行——没有窗口弹出，去右下角托盘找一个**灰色圆点**图标
2. 右键图标 → 勾选「防锁屏」→ 图标变**绿色**，开始生效
3. 再次点击取消勾选 → 图标变灰，恢复正常锁屏
4. 右键「退出」关闭程序

## 构建

本项目使用 Windows 自带的 .NET Framework 编译器，**无需安装 .NET SDK 或任何依赖**。

**方法一：双击编译**

直接双击 `build.bat`，成功后会在同目录生成 `AntiLock.exe`。

**方法二：命令行**

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe ^
  /nologo /target:winexe /platform:anycpu ^
  /reference:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Windows.Forms.dll" ^
  /reference:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Drawing.dll" ^
  /out:AntiLock.exe AntiLock.cs
```

运行需要 Windows + .NET Framework 4.x（Win7 及以上系统自带）。

## 项目结构

```
No-lock/
├── AntiLock.cs     # 全部源码，单文件
├── build.bat       # 一键编译脚本
├── LICENSE
└── README.md
```

## 自定义

- **注入间隔**：修改 `AntiLock.cs` 中 `_timer.Interval = 60000`（单位毫秒）。若公司策略非常激进（如 1 分钟内即锁），调小此值
- **注入的按键**：默认 `VK_F15`。如需改为其他按键，修改 `VK_F15` 常量

## 许可证

[MIT License](./LICENSE)
