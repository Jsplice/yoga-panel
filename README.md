[English](README.md) | [简体中文](README.zh-Hans.md) | [Deutsch](README.de.md)

# Yoga Panel

A lean control center for the **Lenovo Yoga 7 2-in-1 16ILL10** (Intel Lunar Lake). It replaces Lenovo Vantage and the Legion Toolkit: two small EXE files (~340 KB), no background service, no account.

**[Overview](https://jsplice.github.io/yoga-panel/) · [Documentation](https://jsplice.github.io/yoga-panel/doku.html) · [Download](https://github.com/Jsplice/yoga-panel/releases/latest/download/YogaPanel.zip)**

![Yoga Panel](docs/screenshot.png)

## Features

- **Live charts**: power stacked by cores, GPU, SoC and RAM; utilization; memory with paging; temperature. Refresh every 0.5–5 s, range from 1 min to 24 h, history kept for 48 h.
- **Performance modes** Battery saver / Intelligent / Extreme (the same as <kbd>Fn</kbd>+<kbd>Q</kbd>) together with the matching Windows power mode, CPU turbo and maximum processor state.
- **Charge modes** Normal / Conservation (~80 %) / Fast, battery health and cycle count.
- **Yoga hardware**: switch the touchscreen, pen and touchpad off, Fn lock, USB charging in standby, keyboard backlight, 60/120 Hz, brightness.
- **Program list**: who is drawing power right now (live) or Windows energy usage per app over the last 24 h.
- **Tray icon** with the current power draw in watts; right-click for performance mode and charge mode. While hidden it takes about 0.2 % of one CPU core.
- **Languages**: English (neutral), Simplified Chinese (`zh-Hans`) and German (`de`). The GUI follows `YOGA_LANG`, then the Windows UI language, then English. The CLI always defaults to English and switches language only when `YOGA_LANG` is set explicitly.

## Installation

1. [Download YogaPanel.zip](https://github.com/Jsplice/yoga-panel/releases/latest/download/YogaPanel.zip) and extract it. `YogaPanel.exe`, `yoga.exe` and the `zh-Hans` / `de` folders with their satellite resources must stay in the same directory.
2. Start `YogaPanel.exe`.

Only the .NET Framework 4.8 that ships with Windows 10/11 is required. The programs are not signed, so SmartScreen asks on first start ("More info" → "Run anyway").

## Command line

English is the canonical command language. The German command names remain available as aliases (`alias` column); the aliases behave exactly like their English counterparts.

| Command | Alias | Effect |
|---|---|---|
| `yoga` / `yoga status` | `s` | Everything at a glance |
| `yoga live [sec]` | `watch`, `w` | Live monitor with hotkeys (1/2/3 mode, c charge, h Hz, k light, f Fn, t touch, s sort, q quit) |
| `yoga top [count]` | — | Processes by CPU, GPU, RAM and ≈ watts |
| `yoga apps [hours] [--battery]` | `energy`, `energie`, `--akku` | Energy per app from the Windows energy estimate (admin/UAC) |
| `yoga battery [--report]` | `bat`, `akku` | Battery health, cycles, voltage; `--report` opens the Windows battery report |
| `yoga mode quiet\|balanced\|performance` | `m`, `modus` | Lenovo performance mode and matching Windows power mode; `--lenovo-only` (alias `--nur-lenovo`) leaves Windows unchanged |
| `yoga winmode efficiency\|balanced\|performance` | `winmodus` | Windows power mode only |
| `yoga charge normal\|conservation\|rapid` | `c`, `laden` | Charge mode (conservation = ~80 % holding mode) |
| `yoga boost on\|off\|efficient [--ac\|--dc]` | — | CPU turbo |
| `yoga cpumax 5-100 [--ac\|--dc]` | — | Maximum processor state |
| `yoga plan [name\|number]` | — | Windows power plans |
| `yoga touch\|pen\|touchpad on\|off` | `stift` (pen) | Input devices (admin/UAC) |
| `yoga fnlock on\|off` | `fn` | Fn lock |
| `yoga keyboard off\|low\|high\|auto` | `kbd`, `tastatur`, `light`, `licht` | Keyboard backlight |
| `yoga usb on\|off` | — | USB charging while off or in standby |
| `yoga hz [60\|120\|min\|max]` | — | Refresh rate of the internal display |
| `yoga brightness [0-100]` | `hell` | Brightness |
| `yoga help` | `-h`, `--help`, `/?`, `hilfe` | Help |

German command names and their arguments (for example `yoga akku`, `yoga modus spar`, `yoga laden schonen`, `yoga tastatur aus`, `yoga hell 50`) keep working through aliases.

### Language selection

```bat
set YOGA_LANG=zh-Hans
yoga help
set YOGA_LANG=de
YogaPanel.exe
```

`YOGA_LANG` accepts `en`, `zh-Hans` and `de`; any other value falls back to English. Without `YOGA_LANG`, the CLI always speaks English and the GUI uses the Windows UI language (English if that language is not supported).

## Building from source

```bat
git clone https://github.com/Jsplice/yoga-panel.git
cd yoga-panel
build.cmd
```

`build.cmd` uses the C# compiler that comes with the .NET Framework in Windows; nothing else has to be installed. It compiles the `.resx` resources with `tools\ResxToResources.cs` and writes the `zh-Hans` and `de` satellite resource assemblies next to the EXEs.

## Technology

All Lenovo features go through the Lenovo driver `\\.\EnergyDrv` (AcpiVpc.sys) and need no administrator rights. Verified on the 16ILL10:

| IOCTL | ACPI | Use |
|---|---|---|
| `0x8310213C` | DYTC | Performance mode: GET = 2; SET battery saver `0x13B001`, max `0x12B001`, standard `0x1FB001` |
| `0x831020F8` | GBMD/SBMC | Charge mode: read 0xFF (bit 5 = conservation, bit 2 = rapid); 3/5 conservation on/off, 7/8 rapid on/off |
| `0x831020E8` | HALS/SALS | Read 2 (bit 10 = Fn lock, bit 7 = USB charging); 0x0E/0x0F Fn lock on/off, 0x0A/0x0B USB on/off |
| `0x83102144` | KBLC | 1 = query type; 2\|type<<4 = read; 3\|type<<4\|level<<16 = set |

The Legion interfaces (`LENOVO_GAMEZONE_DATA` and friends) exist on the Yoga, but its firmware does not implement them; that is why the Legion Toolkit does not work well here.

Measurements: Intel RAPL via the "Energy Meter" Windows performance counters (watts for SoC, cores, GPU and RAM), PDH with English counter names (independent of the system language), processes via `NtQuerySystemInformation`, app energy via `powercfg /srumutil`. More in the [documentation](https://jsplice.github.io/yoga-panel/doku.html#technology).

## License

[MIT](LICENSE). Not an official Lenovo product; use at your own risk.
