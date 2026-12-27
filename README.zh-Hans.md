[English](README.md) | [简体中文](README.zh-Hans.md) | [Deutsch](README.de.md)

# Yoga Panel

一款面向 **Lenovo Yoga 7 2-in-1 16ILL10**（Intel Lunar Lake）的精简控制中心。它可替代 Lenovo Vantage 和 Legion Toolkit：仅两个小型 EXE 文件（约 340 KB），无后台服务，无需账户。

**[概览](https://jsplice.github.io/yoga-panel/zh-Hans/) · [文档](https://jsplice.github.io/yoga-panel/zh-Hans/doku.html) · [下载](https://github.com/Jsplice/yoga-panel/releases/latest/download/YogaPanel.zip)**

![Yoga Panel](docs/screenshot.png)

## 功能

- **实时图表**：按核心、GPU、SoC 和 RAM 堆叠显示的功耗；利用率；带分页的内存；温度。刷新间隔 0.5–5 秒，时间范围 1 分钟至 24 小时，历史记录保留 48 小时。
- **性能模式**：节能 / 智能 / 极致（与 <kbd>Fn</kbd>+<kbd>Q</kbd> 相同），同时设置对应的 Windows 电源模式、CPU 睿频和最大处理器状态。
- **充电模式**：标准 / 保养（约 80 %）/ 快充，以及电池健康度和循环次数。
- **Yoga 硬件**：关闭触摸屏、触控笔和触控板，Fn 锁定，关机/待机时 USB 充电，键盘背光，60/120 Hz，亮度。
- **程序列表**：当前哪些程序在耗电（实时），或过去 24 小时内各应用的 Windows 能耗。
- **托盘图标**：显示当前芯片功耗（瓦特）；右键可切换性能模式和充电模式。隐藏时约占一个 CPU 核心的 0.2 %。
- **语言**：英语（中性资源）、简体中文（`zh-Hans`）和德语（`de`）。界面优先遵循 `YOGA_LANG`，其次为 Windows 界面语言，最后为英语。CLI 始终默认使用英语，仅在显式设置 `YOGA_LANG` 时切换语言。

## 安装

1. [下载 YogaPanel.zip](https://github.com/Jsplice/yoga-panel/releases/latest/download/YogaPanel.zip) 并解压。`YogaPanel.exe`、`yoga.exe` 以及包含语言资源的 `zh-Hans` / `de` 文件夹必须保留在同一目录中。
2. 启动 `YogaPanel.exe`。

仅需 Windows 10/11 自带的 .NET Framework 4.8。这些程序未签名，因此首次启动时 SmartScreen 会提示（“更多信息” → “仍然运行”）。

## 命令行

英语是标准命令语言。德语命令名仍作为别名保留（`alias` 列），行为与对应的英语命令完全相同。

| 命令 (Command) | 别名 (Alias) | 作用 (Effect) |
|---|---|---|
| `yoga` / `yoga status` | `s` | 一览全部状态 (Everything at a glance) |
| `yoga live [sec]` | `watch`, `w` | 实时监控，带快捷键 (Live monitor with hotkeys) |
| `yoga top [count]` | — | 按 CPU、GPU、RAM 与 ≈ 瓦特排列程序 (Processes by CPU, GPU, RAM and ≈ watts) |
| `yoga apps [hours] [--battery]` | `energy`, `energie`, `--akku` | 按 Windows 能耗估算显示各应用能耗 (Energy per app from the Windows energy estimate; admin/UAC) |
| `yoga battery [--report]` | `bat`, `akku` | 电池健康度、循环次数、电压；`--report` 打开 Windows 电池报告 (Battery health, cycles, voltage; report opens the Windows battery report) |
| `yoga mode quiet\|balanced\|performance` | `m`, `modus` | Lenovo 性能模式及对应的 Windows 电源模式；`--lenovo-only`（别名 `--nur-lenovo`）不修改 Windows 设置 (Lenovo performance mode and matching Windows power mode; leaves Windows unchanged) |
| `yoga winmode efficiency\|balanced\|performance` | `winmodus` | 仅设置 Windows 电源模式 (Windows power mode only) |
| `yoga charge normal\|conservation\|rapid` | `c`, `laden` | 充电模式 (Charge mode; conservation = ~80 % holding mode) |
| `yoga boost on\|off\|efficient [--ac\|--dc]` | — | CPU 睿频 (CPU turbo) |
| `yoga cpumax 5-100 [--ac\|--dc]` | — | 最大处理器状态 (Maximum processor state) |
| `yoga plan [name\|number]` | — | Windows 电源计划 (Windows power plans) |
| `yoga touch\|pen\|touchpad on\|off` | `stift`（触控笔） | 输入设备 (Input devices; admin/UAC) |
| `yoga fnlock on\|off` | `fn` | Fn 锁定 (Fn lock) |
| `yoga keyboard off\|low\|high\|auto` | `kbd`, `tastatur`, `light`, `licht` | 键盘背光 (Keyboard backlight) |
| `yoga usb on\|off` | — | 关机或待机时 USB 充电 (USB charging while off or in standby) |
| `yoga hz [60\|120\|min\|max]` | — | 内置显示屏刷新率 (Refresh rate of the internal display) |
| `yoga brightness [0-100]` | `hell` | 亮度 (Brightness) |
| `yoga help` | `-h`, `--help`, `/?`, `hilfe` | 帮助 (Help) |

德语命令名称及其参数（例如 `yoga akku`、`yoga modus spar`、`yoga laden schonen`、`yoga tastatur aus`、`yoga hell 50`）可通过别名继续使用。

### 语言选择

```bat
set YOGA_LANG=zh-Hans
yoga help
set YOGA_LANG=de
YogaPanel.exe
```

`YOGA_LANG` 支持 `en`、`zh-Hans` 和 `de`；任何其他值都将回退到英语。若未设置 `YOGA_LANG`，CLI 始终使用英语，GUI 则使用 Windows 界面语言（若该语言不受支持，则使用英语）。

## 从源代码构建

```bat
git clone https://github.com/Jsplice/yoga-panel.git
cd yoga-panel
build.cmd
```

`build.cmd` 使用 Windows 中 .NET Framework 自带的 C# 编译器，无需安装其他内容。它通过 `tools\ResxToResources.cs` 将 `.resx` 资源编译为 `.resources`，并在 EXE 旁生成 `zh-Hans` 和 `de` 卫星资源程序集。

## 技术

所有 Lenovo 功能均通过 Lenovo 驱动程序 `\\.\EnergyDrv`（`AcpiVpc.sys`）实现，无需管理员权限。已在 16ILL10 上验证：

| IOCTL | ACPI | 用途 |
|---|---|---|
| `0x8310213C` | DYTC | 性能模式：GET = 2；SET 节能 `0x13B001`，最大 `0x12B001`，标准 `0x1FB001` |
| `0x831020F8` | GBMD/SBMC | 充电模式：读取 0xFF（第 5 位 = 保养，第 2 位 = 快充）；3/5 开启/关闭保养，7/8 开启/关闭快充 |
| `0x831020E8` | HALS/SALS | 读取 2（第 10 位 = Fn 锁定，第 7 位 = USB 充电）；0x0E/0x0F 开启/关闭 Fn 锁定，0x0A/0x0B 开启/关闭 USB 充电 |
| `0x83102144` | KBLC | 1 = 查询类型；2\|type<<4 = 读取；3\|type<<4\|level<<16 = 设置（类型 3：档位 0–3，3 = 自动） |

Legion 接口（`LENOVO_GAMEZONE_DATA` 等）在 Yoga 上存在，但其固件并未实现这些接口；因此 Legion Toolkit 在此只能部分工作。

测量：通过 Windows 性能计数器 "Energy Meter" 获取 Intel RAPL 数据（SoC、核心、GPU 和 RAM 的瓦特值）；计数器通过 PDH 以英文名称查询，因此不受系统语言影响；进程通过 `NtQuerySystemInformation` 获取；应用能耗通过 `powercfg /srumutil` 获取。更多详情请参阅[文档](https://jsplice.github.io/yoga-panel/zh-Hans/doku.html#technology)。

## 许可证

[MIT](LICENSE)。这不是 Lenovo 官方产品；使用风险自负。
