[English](README.md) | [简体中文](README.zh-Hans.md) | [Deutsch](README.de.md)

# Yoga Panel

Schlanke Steuerzentrale für das **Lenovo Yoga 7 2-in-1 16ILL10** (Intel Lunar Lake). Ersetzt Lenovo Vantage und das Legion Toolkit: zwei kleine EXE-Dateien (~340 KB), kein Hintergrunddienst, kein Konto.

**[Übersicht](https://jsplice.github.io/yoga-panel/de/) · [Dokumentation](https://jsplice.github.io/yoga-panel/de/doku.html) · [Download](https://github.com/Jsplice/yoga-panel/releases/latest/download/YogaPanel.zip)**

![Yoga Panel](docs/screenshot.png)

## Funktionen

- **Live-Diagramme**: Leistung gestapelt nach Kernen, GPU, SoC und RAM; Auslastung; Arbeitsspeicher mit Paging; Temperatur. Aktualisierung alle 0,5–5 s, Zeitraum 1 min bis 24 h, Verlauf 48 h lang gespeichert.
- **Leistungsmodi**: Akku sparen / Intelligent / Extrem (wie <kbd>Fn</kbd>+<kbd>Q</kbd>) samt passendem Windows-Energiemodus, CPU-Turbo und maximaler Prozessorleistung.
- **Lademodi**: Normal / Schonen (~80 %) / Schnell, Akku-Gesundheit und Zyklen.
- **Yoga-Hardware**: Touchscreen, Stift und Touchpad abschalten, Fn-Lock, USB-Laden im Standby, Tastaturlicht, 60/120 Hz, Helligkeit.
- **Programmliste**: wer gerade Strom zieht (live) oder der Windows-Energieverbrauch pro App der letzten 24 h.
- **Tray-Symbol** mit der aktuellen Leistungsaufnahme in Watt; Rechtsklick für Leistungsmodus und Lademodus. Versteckt benötigt die App etwa 0,2 % eines CPU-Kerns.
- **Sprachen**: Englisch (neutral), vereinfachtes Chinesisch (`zh-Hans`) und Deutsch (`de`). Die Oberfläche folgt `YOGA_LANG`, dann der Windows-Anzeigesprache und schließlich Englisch. Die Kommandozeile ist standardmäßig immer Englisch und wechselt die Sprache nur, wenn `YOGA_LANG` ausdrücklich gesetzt ist.

## Installation

1. [YogaPanel.zip](https://github.com/Jsplice/yoga-panel/releases/latest/download/YogaPanel.zip) herunterladen und entpacken. `YogaPanel.exe`, `yoga.exe` sowie die Ordner `zh-Hans` und `de` mit ihren Satelliten-Ressourcen müssen im selben Ordner liegen.
2. `YogaPanel.exe` starten.

Voraussetzung ist nur das .NET Framework 4.8, das in Windows 10/11 enthalten ist. Die Programme sind nicht signiert, SmartScreen fragt daher beim ersten Start nach („Weitere Informationen“ → „Trotzdem ausführen“).

## Kommandozeile

Englisch ist die Standard-Befehlssprache. Die deutschen Befehlsnamen bleiben als Aliase erhalten (Spalte `Alias`); die Aliase verhalten sich genau wie ihre englischen Gegenstücke.

| Befehl | Alias | Wirkung |
|---|---|---|
| `yoga` / `yoga status` | `s` | Alles auf einen Blick |
| `yoga live [sec]` | `watch`, `w` | Live-Monitor mit Hotkeys (1/2/3 Modus, c Laden, h Hz, k Licht, f Fn, t Touch, s Sortierung, q Ende) |
| `yoga top [count]` | — | Programme nach CPU, GPU, RAM und ≈ Watt |
| `yoga apps [hours] [--battery]` | `energy`, `energie`, `--akku` | Energieverbrauch pro App laut Windows-Energieschätzung (Admin/UAC) |
| `yoga battery [--report]` | `bat`, `akku` | Akku-Gesundheit, Zyklen, Spannung; `--report` öffnet den Windows-Akkubericht |
| `yoga mode quiet\|balanced\|performance` | `m`, `modus` | Lenovo-Leistungsmodus und passender Windows-Energiemodus; `--lenovo-only` (Alias `--nur-lenovo`) lässt Windows unverändert |
| `yoga winmode efficiency\|balanced\|performance` | `winmodus` | Nur den Windows-Energiemodus |
| `yoga charge normal\|conservation\|rapid` | `c`, `laden` | Lademodus (Schonen = Erhaltungsmodus ~80 %) |
| `yoga boost on\|off\|efficient [--ac\|--dc]` | — | CPU-Turbo |
| `yoga cpumax 5-100 [--ac\|--dc]` | — | Maximale Prozessorleistung |
| `yoga plan [name\|number]` | — | Windows-Energiepläne |
| `yoga touch\|pen\|touchpad on\|off` | `stift` (Stift) | Eingabegeräte (Admin/UAC) |
| `yoga fnlock on\|off` | `fn` | Fn-Lock |
| `yoga keyboard off\|low\|high\|auto` | `kbd`, `tastatur`, `light`, `licht` | Tastaturbeleuchtung |
| `yoga usb on\|off` | — | USB-Laden, wenn das Gerät aus ist oder schläft |
| `yoga hz [60\|120\|min\|max]` | — | Bildwiederholrate des internen Displays |
| `yoga brightness [0-100]` | `hell` | Helligkeit |
| `yoga help` | `-h`, `--help`, `/?`, `hilfe` | Hilfe |

Deutsche Befehlsnamen und ihre Argumente (zum Beispiel `yoga akku`, `yoga modus spar`, `yoga laden schonen`, `yoga tastatur aus`, `yoga hell 50`) funktionieren über Aliase weiter.

### Sprachauswahl

```bat
set YOGA_LANG=zh-Hans
yoga help
set YOGA_LANG=de
YogaPanel.exe
```

`YOGA_LANG` akzeptiert `en`, `zh-Hans` und `de`; jeder andere Wert fällt auf Englisch zurück. Ohne `YOGA_LANG` spricht die Kommandozeile immer Englisch und die Oberfläche verwendet die Windows-Anzeigesprache (Englisch, wenn diese Sprache nicht unterstützt wird).

## Aus dem Quellcode bauen

```bat
git clone https://github.com/Jsplice/yoga-panel.git
cd yoga-panel
build.cmd
```

`build.cmd` nutzt den C#-Compiler, der mit dem .NET Framework in Windows mitkommt; es muss nichts installiert werden. Es kompiliert die `.resx`-Ressourcen mit `tools\ResxToResources.cs` und schreibt die Satelliten-Ressourcenassemblys für `zh-Hans` und `de` neben die EXEs.

## Technik

Alle Lenovo-Funktionen laufen über den Lenovo-Treiber `\\.\EnergyDrv` (AcpiVpc.sys) und brauchen keine Admin-Rechte. Auf dem 16ILL10 verifiziert:

| IOCTL | ACPI | Nutzung |
|---|---|---|
| `0x8310213C` | DYTC | Leistungsmodus: GET = 2; SET Akku sparen `0x13B001`, max `0x12B001`, Standard `0x1FB001` |
| `0x831020F8` | GBMD/SBMC | Lademodus: 0xFF lesen (Bit 5 = schonen, Bit 2 = schnell); 3/5 schonen an/aus, 7/8 schnell an/aus |
| `0x831020E8` | HALS/SALS | 2 lesen (Bit 10 = Fn-Lock, Bit 7 = USB-Laden); 0x0E/0x0F Fn-Lock an/aus, 0x0A/0x0B USB an/aus |
| `0x83102144` | KBLC | 1 = Typ abfragen; 2\|Typ<<4 = lesen; 3\|Typ<<4\|Stufe<<16 = setzen (Typ 3: Stufen 0–3, 3 = auto) |

Die Legion-Schnittstellen (`LENOVO_GAMEZONE_DATA` & Co.) gibt es zwar, die Firmware des Yoga implementiert sie aber nicht. Deshalb funktioniert das Legion Toolkit hier schlecht.

Messwerte: Intel RAPL über die Leistungszähler „Energy Meter“ (Watt für SoC, Kerne, GPU und RAM), PDH mit englischen Zählernamen (unabhängig von der Systemsprache), Prozesse über `NtQuerySystemInformation`, App-Energie über `powercfg /srumutil`. Mehr in der [Dokumentation](https://jsplice.github.io/yoga-panel/de/doku.html#technik).

## Lizenz

[MIT](LICENSE). Kein offizielles Lenovo-Produkt; Nutzung auf eigene Verantwortung.

Die ursprüngliche deutsche Fassung dieser Anleitung ist als [README.orig.md](README.orig.md) archiviert.
