<div align="center">

# 🟢 WakeDot

### Windows 防锁屏与保持唤醒小工具

**人在看，手没动，电脑也别锁。**

一个轻量、便携、无需安装的 Windows 托盘小工具，帮助防止电脑因空闲而自动锁屏、进入屏保或休眠，全程不移动鼠标。

*A tiny Windows keep-awake tray app and mouse jiggler alternative that prevents idle screen lock without moving the cursor.*

**简体中文** · [English](README_EN.md)

![Windows](https://img.shields.io/badge/platform-Windows-0078D6?logo=windows&logoColor=white)
![C#](https://img.shields.io/badge/language-C%23-512BD4?logo=dotnet&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.x-512BD4)
![Zero Dependencies](https://img.shields.io/badge/dependencies-zero-success)
[![Latest Release](https://img.shields.io/github/v/release/JeyooZ/WakeDot?label=release)](https://github.com/JeyooZ/WakeDot/releases/latest)
[![MIT License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

`🔘 灰色：暂停`　·　`🟢 绿色：运行中`

**[⬇️ 下载 WakeDot.exe](https://github.com/JeyooZ/WakeDot/releases/latest/download/WakeDot.exe)**　·　[📖 图文使用说明](output/pdf/WakeDot使用说明书.pdf)

</div>

---

## 这是什么？

你有没有遇到过这种时刻：

- 正在读一份很长的文档，眼睛还在看，手没动鼠标——屏幕突然锁了；
- 盯着监控大屏、数据看板或任务进度，离开倒杯水——回来又要输密码；
- 开着视频会议、演示或远程会话，自己没操作——自动锁屏突然打断节奏；
- 正在下载文件、编译代码、渲染视频，或让 Codex、Claude Code 等 AI Agent 执行长时间任务——不希望电脑中途休眠；
- 公司电脑的锁屏时间由组策略（GPO）统一设置，普通用户没有权限修改。

**WakeDot** 就是为这些场景准备的。

`Wake` 是保持清醒，`Dot` 是托盘里的小圆点：**一个小绿点，让电脑保持清醒。**

它安静地待在 Windows 右下角托盘里。开启后，每 60 秒发送一次几乎不会被使用的 `F15` 按键，让 Windows 知道“人还在电脑前”，从而避免基于空闲时间触发的屏保或自动锁屏。

不移动鼠标，不弹窗口，不联网，也不需要管理员权限。需要时点一下，不需要时再点一下。

如果你正在寻找一个 Windows 防锁屏、防休眠或 keep-awake 工具，一个不移动光标的 mouse jiggler 替代品，或者一个比大型软件更简单的 Caffeine / PowerToys Awake 类便携工具，WakeDot 正适合这些需求。

> [!IMPORTANT]
> 这是一个会模拟键盘输入的工具，并可能绕过组织设置的空闲锁屏策略。它不会隐藏自身，也不保证能绕过所有安全软件或企业策略。请只在你有权使用的设备上运行，并遵守所在组织的安全规定。

## ✨ 为什么它很省心

- **一个 exe，双击即用**：无需安装程序、后台服务或第三方依赖。
- **不碰鼠标指针**：使用 `F15`，不会像传统 mouse jiggler 那样让光标来回移动。
- **托盘里一眼看状态**：灰色是暂停，绿色是工作中。
- **不打断当前操作**：不会输入文字，也不会抢走正在使用的软件窗口。
- **支持开机自启**：可选，写入当前用户的启动项，不需要管理员权限。
- **记住上次状态**：下次启动可自动恢复“防锁屏”开关。
- **只允许一个实例**：重复双击不会堆出多个托盘图标或重复发送按键。
- **完全离线**：没有账号、网络请求、遥测、广告或数据收集。
- **源码很短**：核心代码只有一个 C# 文件，方便审查、修改和自行编译。

## 🚀 三步开始使用

### 1. 获取程序

直接下载最新版 [WakeDot.exe](https://github.com/JeyooZ/WakeDot/releases/latest/download/WakeDot.exe)，或者打开 [Releases](https://github.com/JeyooZ/WakeDot/releases/latest) 查看版本说明和 SHA-256 校验文件。

如果更愿意自己检查和生成程序，也可以按下方的[从源码构建](#build-from-source)说明自行编译。

### 2. 双击运行

双击 `WakeDot.exe`。程序不会弹出主窗口，这是正常的——它会安静地进入屏幕右下角的通知区域。

如果没有看到图标，点一下任务栏右侧的 `^`，展开隐藏图标。

### 3. 右键图标，点「防锁屏」

| 你看到的状态 | 代表什么 |
| --- | --- |
| 🔘 灰色圆点 | 防锁屏已暂停，系统会按原来的规则锁屏 |
| 🟢 绿色圆点 | 防锁屏已开启，程序会每 60 秒发送一次 F15 |

也可以双击托盘图标，快速切换开关。

想看更细的图文步骤，可以打开 [《WakeDot 使用说明书》](output/pdf/WakeDot使用说明书.pdf)。

## 🖱️ 托盘菜单

| 菜单项 | 作用 |
| --- | --- |
| **防锁屏** | 开启或暂停防锁屏功能 |
| **开机自启** | 登录 Windows 后自动运行 WakeDot |
| **退出** | 彻底关闭程序，停止发送 F15 |

### 开机后自动生效

同时勾选「开机自启」和「防锁屏」即可。程序会记住当前状态，下次登录 Windows 后自动启动并恢复工作。

> [!NOTE]
> 开机自启记录的是 `WakeDot.exe` 当前的完整路径。移动 exe 前，请先取消「开机自启」；移动后再重新勾选。

从旧版 AntiLock 升级时，WakeDot 首次启动会自动迁移已保存的开关状态和开机启动项，并清理旧名称对应的注册表项。

## ⚙️ 它是怎么工作的？

Windows 会根据“多久没有收到用户输入”来判断电脑是否空闲。很多屏保和自动锁屏策略都依赖这个空闲计时器。

WakeDot 开启后会：

1. 立即通过 Windows 原生 `SendInput` API 发送一次 `F15` 按下和抬起；
2. 之后每 60 秒重复一次；
3. 暂停或退出后立即停止，不修改屏保超时、锁屏时间或电源计划。

之所以选择 `F15`，是因为普通键盘通常没有这个按键，大多数软件也不会给它绑定功能。与会移动光标的 mouse jiggler 相比，它在日常使用中更安静。

> 绿色图标表示 WakeDot 的定时任务已经开启，不代表系统一定接受了模拟输入。部分安全软件、权限边界或企业策略可能拦截 `SendInput`，请在自己的 Windows 环境中验证效果。

## 🆚 和其他保持唤醒方式有什么区别？

| 方式 | 主要作用 | 鼠标会动吗？ | 备注 |
| --- | --- | --- | --- |
| 修改系统锁屏/屏保设置 | 改变超时时间 | 不会 | 可能需要权限，也可能被 GPO 锁定 |
| Caffeine / `SetThreadExecutionState` | 防止系统或显示器休眠 | 不会 | 不一定能重置基于“用户空闲”的锁屏计时 |
| Mouse Jiggler | 模拟鼠标活动 | 通常会 | 某些实现支持“虚拟移动” |
| **WakeDot** | 通过 F15 重置空闲计时 | **不会** | 轻量、托盘运行、随时可停 |

WakeDot 解决的是“人在看，但暂时没有键鼠操作”的问题。它不是在线状态伪装器，也不承诺改变 Teams、Slack 或其他软件自己的在线状态判断。

## 🔒 隐私、权限与系统改动

WakeDot 的行为是透明的：

- 不联网，不上传任何数据；
- 不读取文件、剪贴板、浏览器或键盘输入内容；
- 不安装服务、驱动或计划任务；
- 不需要管理员权限；
- 不修改 Windows 的锁屏时间、屏保配置或电源计划；
- 会保存两个当前用户级别的注册表设置。

| 注册表位置 | 什么时候写入 | 用途 |
| --- | --- | --- |
| `HKCU\Software\WakeDot` | 程序启动及切换状态时 | 记住「防锁屏」开关 |
| `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` 中的 `WakeDot` | 勾选「开机自启」时 | 登录 Windows 后自动启动 |

这些注册表项都位于当前用户（`HKCU`）下，不需要管理员权限。

## 🧹 退出与彻底移除

只是暂时不用：右键托盘图标，取消「防锁屏」。

彻底关闭：右键托盘图标，点击「退出」。关闭后不会继续发送 F15，Windows 会恢复原来的空闲锁屏行为。

如果想完整移除：

1. 如果勾选过「开机自启」，先取消勾选；
2. 点击「退出」；
3. 删除 `WakeDot.exe`；
4. 如需同时删除保存的开关状态，在命令提示符执行：

```bat
reg delete "HKCU\Software\WakeDot" /f
```

如果已经删除了 exe，却忘记关闭开机自启，可以清理这个精确的启动项：

```bat
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Run" /v WakeDot /f
```

<a id="build-from-source"></a>

## 🛠️ 从源码构建

项目使用 .NET Framework 自带的 C# 编译器，不需要 Visual Studio、NuGet 或第三方库。

### 最简单的方法

在 64 位 Windows 上双击 `build.bat`。成功后，同目录会生成 `WakeDot.exe`。

### 命令行构建

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe ^
  /nologo /target:winexe /platform:anycpu ^
  /reference:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Windows.Forms.dll" ^
  /reference:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Drawing.dll" ^
  /out:WakeDot.exe WakeDot.cs
```

### 运行与构建要求

- Windows 7 或更高版本；
- .NET Framework 4.x；
- Windows 7 可能需要单独安装 .NET Framework 4.x；
- 当前 `build.bat` 使用 64 位 Framework 编译器路径，适用于常见的 64 位 Windows 环境。

## 📁 项目结构

```text
WakeDot/
├── WakeDot.cs                         # 全部核心源码
├── build.bat                           # Windows 一键构建脚本
├── README.md                           # 中文说明
├── README_EN.md                        # English README
├── output/
│   └── pdf/
│       └── WakeDot使用说明书.pdf         # 面向普通用户的图文手册
├── LICENSE
└── .gitignore
```

## ❓ 常见问题

<details>
<summary><strong>双击以后什么都没发生？</strong></summary>

没有主窗口是正常的。请检查任务栏右侧通知区域和 `^` 隐藏图标。如果程序因为运行环境或安全策略启动失败，则不会出现托盘图标。

</details>

<details>
<summary><strong>它会影响打字、视频或游戏吗？</strong></summary>

WakeDot 不移动鼠标，也不会输入可见字符。不过 `F15` 仍然是一种模拟键盘事件，少数软件、游戏或全局快捷键工具可能会检测到它。遇到冲突时请暂停或退出程序。

</details>

<details>
<summary><strong>运行下载、编译、渲染、Codex 或 Claude Code 长任务时可以使用吗？</strong></summary>

可以。WakeDot 适合在你需要观察或等待长时间任务、但暂时没有键鼠操作时保持 Windows 活跃。它只负责减少空闲锁屏或休眠造成的打断，不能保证任务本身不会因为网络、软件错误或企业策略而停止。

</details>

<details>
<summary><strong>它和 Mouse Jiggler、Caffeine 或 PowerToys Awake 有什么区别？</strong></summary>

传统 Mouse Jiggler 通常通过鼠标活动保持电脑在线；WakeDot 改用不常见的 `F15` 输入，所以不会移动光标。Caffeine 和 PowerToys Awake 常用系统电源请求来防止休眠，而 WakeDot 主要重置 Windows 的用户空闲计时，更侧重于减少基于空闲时间触发的屏保和自动锁屏。

</details>

<details>
<summary><strong>为什么 Windows 提示“未知发布者”？</strong></summary>

个人开源项目发布的 exe 如果没有商业代码签名，Windows SmartScreen 或安全软件可能会显示提醒。请只从本仓库的 Releases 下载，或直接阅读源码后自行构建。

</details>

<details>
<summary><strong>公司 IT 或安全软件能发现它吗？</strong></summary>

有可能。WakeDot 不包含隐藏、伪装或规避监控的功能。进程、注册表启动项和模拟输入都可能被系统管理工具看到。不要把它当作绕过检测的工具。

</details>

<details>
<summary><strong>它一定能阻止锁屏吗？</strong></summary>

不能保证。它主要针对依赖 Windows 用户空闲时间的屏保和锁屏机制。如果组织使用了其他安全软件、远程策略或忽略模拟输入的检测方式，WakeDot 可能无效。

</details>

## 🤝 参与贡献

欢迎提交 Issue 和 Pull Request，包括：

- 不同 Windows 版本的兼容性反馈；
- 更可靠的状态检测和错误提示；
- 构建、发布和文档改进；
- 翻译与使用说明修正。

提交问题时，请说明 Windows 版本、.NET Framework 版本、复现步骤，以及是否受到企业安全策略或安全软件限制。请不要上传公司内部信息。

## 📄 许可证

本项目使用 [MIT License](LICENSE)。
