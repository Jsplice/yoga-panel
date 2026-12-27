// yoga.exe – schlankes Steuer- und Statistik-Tool für Lenovo Yoga (getestet: Yoga 7 2-in-1 16ILL10).
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Win32;

namespace YogaTool
{
    static class C
    {
        public static bool On = true;
        static string W(string code, string s) { return On ? "\x1b[" + code + "m" + s + "\x1b[0m" : s; }
        public static string Dim(string s) { return W("90", s); }
        public static string Bold(string s) { return W("1", s); }
        public static string Green(string s) { return W("32", s); }
        public static string Yellow(string s) { return W("33", s); }
        public static string Red(string s) { return W("31", s); }
        public static string Cyan(string s) { return W("36", s); }

        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern IntPtr GetStdHandle(int n);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool GetConsoleMode(IntPtr h, out int m);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool SetConsoleMode(IntPtr h, int m);
        public static void Init()
        {
            if (Console.IsOutputRedirected) { On = false; return; }
            IntPtr h = GetStdHandle(-11); int m;
            if (!GetConsoleMode(h, out m) || !SetConsoleMode(h, m | 4)) On = false;
        }
    }

    class Program
    {
        static string F(double v, int d) { return double.IsNaN(v) ? "–" : v.ToString("N" + d, CultureInfo.CurrentCulture); }

        static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Lang.Apply(Lang.ForCli()); // English by default; follows YOGA_LANG when set
            C.Init();
            string elevOut = null;
            if (args.Length >= 2 && args[0] == "--elev-out")
            {
                elevOut = args[1];
                args = args.Skip(2).ToArray();
                var sw = new StreamWriter(elevOut, false, new UTF8Encoding(false)); sw.AutoFlush = true;
                Console.SetOut(sw); Console.SetError(sw); C.On = false;
            }
            try { return Run(args); }
            catch (NeedAdmin) { return Elevate(args); }
            catch (Exception e) { Console.Error.WriteLine(C.Red(L.Get("Error_Prefix")) + e.Message); return 1; }
            finally { if (elevOut != null) Console.Out.Flush(); }
        }

        class NeedAdmin : Exception { }

        static bool IsAdmin() { return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator); }
        static void RequireAdmin() { if (!IsAdmin()) throw new NeedAdmin(); }

        // Startet dieselbe Aktion mit Admin-Rechten (UAC) und gibt deren Ausgabe hier aus.
        static int Elevate(string[] args)
        {
            string tmp = Path.Combine(Path.GetTempPath(), "yoga-elev-" + Guid.NewGuid().ToString("N") + ".txt");
            var psi = new ProcessStartInfo(Process.GetCurrentProcess().MainModule.FileName,
                "--elev-out " + Quote(tmp) + " " + string.Join(" ", args.Select(Quote)));
            psi.Verb = "runas"; psi.UseShellExecute = true; psi.WindowStyle = ProcessWindowStyle.Hidden;
            Console.WriteLine(C.Dim(L.Get("CLI_AdminNeeded")));
            try
            {
                var p = Process.Start(psi); p.WaitForExit();
                if (File.Exists(tmp)) { Console.Write(File.ReadAllText(tmp, Encoding.UTF8)); File.Delete(tmp); }
                return p.ExitCode;
            }
            catch (Win32Exception e) { if (e.NativeErrorCode == 1223) { Console.WriteLine(L.Get("CLI_Cancelled")); return 2; } throw; }
        }
        static string Quote(string s) { return s.Length > 0 && s.IndexOfAny(new[] { ' ', '"', '\t' }) < 0 ? s : "\"" + s.Replace("\"", "\\\"") + "\""; }

        static int Run(string[] a)
        {
            string cmd = a.Length > 0 ? a[0].ToLowerInvariant() : "status";
            string[] rest = a.Skip(1).ToArray();
            string arg = rest.Length > 0 ? rest[0].ToLowerInvariant() : null;
            switch (cmd)
            {
                case "status": case "s": Status(); return 0;
                case "live": case "watch": case "w": Live(arg); return 0;
                case "top": Top(arg); return 0;
                case "apps": case "energy": case "energie": Apps(rest); return 0;
                case "akku": case "battery": case "bat": Battery(rest); return 0;
                case "modus": case "mode": case "m": Mode(rest); return 0;
                case "winmodus": case "winmode": WinMode(arg); return 0;
                case "laden": case "charge": case "c": Charge(arg); return 0;
                case "boost": Boost(rest); return 0;
                case "cpumax": CpuMax(rest); return 0;
                case "plan": Plan(rest); return 0;
                case "touch": case "touchscreen": Device("touch", arg); return 0;
                case "stift": case "pen": Device("pen", arg); return 0;
                case "touchpad": case "tp": Device("touchpad", arg); return 0;
                case "fnlock": case "fn": FnLock(arg); return 0;
                case "usb": Usb(arg); return 0;
                case "keyboard": case "kbd": case "tastatur": case "light": case "licht": Kbd(arg); return 0;
                case "hz": Hz(arg); return 0;
                case "hell": case "brightness": Bright(arg); return 0;
                case "hilfe": case "help": case "-h": case "--help": case "/?": Help(); return 0;
                default: Console.WriteLine(L.F("CLI_UnknownCommand", cmd)); Help(); return 1;
            }
        }

        static void Help()
        {
            Console.WriteLine(C.Bold("yoga") + L.Get("CLI_HelpTitle") + "\n");
            string[][] rows = {
                new[]{ L.Get("CLI_HelpGroup_Overview"), "" },
                new[]{ L.Get("CLI_HelpCmd_Status"), L.Get("CLI_HelpDesc_Status") },
                new[]{ L.Get("CLI_HelpCmd_Live"), L.Get("CLI_HelpDesc_Live") },
                new[]{ L.Get("CLI_HelpCmd_Top"), L.Get("CLI_HelpDesc_Top") },
                new[]{ L.Get("CLI_HelpCmd_Apps"), L.Get("CLI_HelpDesc_Apps") },
                new[]{ L.Get("CLI_HelpCmd_Battery"), L.Get("CLI_HelpDesc_Battery") },
                new[]{ L.Get("CLI_HelpGroup_Energy"), "" },
                new[]{ L.Get("CLI_HelpCmd_Mode"), L.Get("CLI_HelpDesc_Mode") },
                new[]{ L.Get("CLI_HelpCmd_WinMode"), L.Get("CLI_HelpDesc_WinMode") },
                new[]{ L.Get("CLI_HelpCmd_Charge"), L.Get("CLI_HelpDesc_Charge") },
                new[]{ L.Get("CLI_HelpCmd_Boost"), L.Get("CLI_HelpDesc_Boost") },
                new[]{ L.Get("CLI_HelpCmd_CpuMax"), L.Get("CLI_HelpDesc_CpuMax") },
                new[]{ L.Get("CLI_HelpCmd_Plan"), L.Get("CLI_HelpDesc_Plan") },
                new[]{ L.Get("CLI_HelpGroup_Hardware"), "" },
                new[]{ L.Get("CLI_HelpCmd_Touch"), L.Get("CLI_HelpDesc_Touch") },
                new[]{ L.Get("CLI_HelpCmd_Pen"), L.Get("CLI_HelpDesc_Pen") },
                new[]{ L.Get("CLI_HelpCmd_Touchpad"), L.Get("CLI_HelpDesc_Touchpad") },
                new[]{ L.Get("CLI_HelpCmd_FnLock"), L.Get("CLI_HelpDesc_FnLock") },
                new[]{ L.Get("CLI_HelpCmd_Keyboard"), L.Get("CLI_HelpDesc_Keyboard") },
                new[]{ L.Get("CLI_HelpCmd_Usb"), L.Get("CLI_HelpDesc_Usb") },
                new[]{ L.Get("CLI_HelpCmd_Hz"), L.Get("CLI_HelpDesc_Hz") },
                new[]{ L.Get("CLI_HelpCmd_Brightness"), L.Get("CLI_HelpDesc_Brightness") },
            };
            foreach (var r in rows)
            {
                if (r[1] == "") Console.WriteLine("\n " + C.Cyan(r[0]));
                else Console.WriteLine("  " + r[0].PadRight(46) + C.Dim(r[1]));
            }
            Console.WriteLine();
            Console.WriteLine(C.Dim(L.Get("CLI_Help_AliasNote")));
            Console.WriteLine();
        }

        // ------------------------------------------------------------------ Status
        static string ModeName(PerfMode m)
        {
            switch (m)
            {
                case PerfMode.Quiet: return L.Get("CLI_Mode_Quiet");
                case PerfMode.Balanced: return L.Get("CLI_Mode_Balanced");
                case PerfMode.Performance: return L.Get("CLI_Mode_Performance");
                default: return L.Get("CLI_Mode_Unknown");
            }
        }
        static string ChargeName(ChargeMode m)
        {
            switch (m)
            {
                case ChargeMode.Normal: return L.Get("CLI_Charge_Normal");
                case ChargeMode.Conservation: return L.Get("CLI_Charge_Conservation");
                case ChargeMode.Rapid: return L.Get("CLI_Charge_Rapid");
                default: return L.Get("CLI_Charge_Unknown");
            }
        }
        static string OnOff(bool b) { return b ? C.Green(L.Get("CLI_On")) : C.Yellow(L.Get("CLI_Off")); }
        static T Try<T>(Func<T> f, T def) { try { return f(); } catch { return def; } }

        static void Line(string label, string value) { Console.WriteLine(" " + C.Dim(L.PadRight(label, 13)) + value); }

        static string Model()
        {
            using (var k = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\BIOS"))
            {
                if (k == null) return "?";
                return k.GetValue("SystemFamily", "") + " (" + k.GetValue("SystemProductName", "") + ") · BIOS " + k.GetValue("BIOSVersion", "");
            }
        }

        static string BatteryLine(BatteryInfo b)
        {
            if (!b.Present) return L.Get("CLI_NoBattery");
            string state = b.Charging ? C.Green(L.F("CLI_ChargingWatts", F(b.Rate / 1000.0, 1)))
                : b.Discharging ? C.Yellow(L.F("CLI_DischargingWatts", F(-b.Rate / 1000.0, 1)))
                : (b.OnAc ? L.Get("CLI_OnAcNotCharging") : "–");
            string left = "";
            if (b.Discharging && b.Rate < 0) left = L.F("CLI_TimeLeft", Dur(b.Remaining * 3600.0 / -b.Rate));
            else if (b.Charging && b.Rate > 0 && b.FullCharged > b.Remaining) left = L.F("CLI_FullIn", Dur((b.FullCharged - b.Remaining) * 3600.0 / b.Rate));
            return C.Bold(F(b.Percent, 0) + " %") + " · " + state + left;
        }
        static string Dur(double sec)
        {
            if (sec <= 0 || double.IsInfinity(sec) || double.IsNaN(sec)) return "?";
            var t = TimeSpan.FromSeconds(sec);
            return (int)t.TotalHours + ":" + t.Minutes.ToString("00") + " h";
        }

        static void Status()
        {
            bool drv = EnergyDrv.Available();
            Console.WriteLine(C.Bold(" " + Model()));
            var b = BatteryInfo.Read();
            Line(L.Get("CLI_Label_Battery"), BatteryLine(b));
            if (b.Present)
                Line(L.Get("CLI_Label_Health"), L.F("CLI_HealthLine", F(b.FullCharged / 1000.0, 1), F(b.Designed / 1000.0, 1), F(b.Health, 0), b.CycleCount));
            if (drv)
            {
                Line(L.Get("CLI_Label_ChargeMode"), Try(() => ChargeName(Lenovo.GetChargeMode()), "?"));
                Line(L.Get("CLI_Label_LenovoMode"), C.Bold(Try(() => ModeName(Lenovo.GetPerfMode()), "?")) + C.Dim(L.Get("CLI_FnQHint")));
            }
            else Line(L.Get("CLI_Label_Lenovo"), C.Red(L.Get("CLI_DriverMissing")));
            Line(L.Get("CLI_Label_Windows"), L.F("CLI_WindowsLine", WinPower.OverlayName(WinPower.GetOverlay()), WinPower.SchemeName(WinPower.ActiveScheme()))
                + (BatteryInfo.SaverOn() ? C.Yellow(L.Get("CLI_EnergySaverSuffix")) : ""));
            Line(L.Get("CLI_Label_CpuTurbo"), L.F("CLI_CpuTurboLine", BoostName(Try(() => (int)WinPower.ReadValue(WinPower.SetBoost, true), -1)),
                BoostName(Try(() => (int)WinPower.ReadValue(WinPower.SetBoost, false), -1))));

            // 0.5 s sample for power/CPU
            using (var pdh = new Pdh())
            {
                pdh.Add("util", @"\Processor Information(_Total)\% Processor Utility");
                pdh.Add("freq", @"\Processor Information(_Total)\Processor Frequency");
                pdh.Add("perf", @"\Processor Information(_Total)\% Processor Performance");
                pdh.Add("rapl", @"\Energy Meter(*)\Power");
                pdh.Add("temp", @"\Thermal Zone Information(*)\High Precision Temperature");
                pdh.Add("pf", @"\Paging File(_Total)\% Usage");
                pdh.Add("pages", @"\Memory\Pages/sec");
                pdh.Collect(); Thread.Sleep(500); pdh.Collect();
                var r = pdh.Array("rapl");
                if (r.Count > 0) Line(L.Get("CLI_Label_Power"), RaplText(r));
                Line(L.Get("CLI_Label_Cpu"), L.F("CLI_CpuLine", F(Math.Min(100, pdh.Value("util")), 0), F(pdh.Value("freq") * pdh.Value("perf") / 100 / 1000, 1), TempText(pdh.Array("temp"))));
                double mt, mu, cu, cl;
                if (Mem.Read(out mt, out mu, out cu, out cl)) Line(L.Get("CLI_Label_Memory"), MemText(mu, mt, cu, cl, pdh.Value("pf"), pdh.Value("pages")));
            }

            string dev = Display.InternalDevice();
            if (dev != null)
            {
                var dm = Display.Current(dev);
                Line(L.Get("CLI_Label_Display"), L.F("CLI_DisplayLine", dm.dmPelsWidth + "×" + dm.dmPelsHeight, C.Bold(dm.dmDisplayFrequency + " Hz"), Try(() => GetBrightness() + " %", "?")));
            }
            if (drv)
            {
                int kt = Try(() => Lenovo.KbdType(), 0);
                string kb = kt > 0 ? Lenovo.KbdName(kt, Try(() => Lenovo.GetKbd(kt), -1)) : "–";
                Line(L.Get("CLI_Label_Keyboard"), L.F("CLI_KeyboardLine", Try(() => OnOff(Lenovo.GetFnLock()), "?"), kb));
                Line(L.Get("CLI_Label_UsbCharging"), L.F("CLI_UsbLine", Try(() => OnOff(Lenovo.GetUsbCharge()), "?")));
            }
            Line(L.Get("CLI_Label_Input"), DevText("touch", L.Get("CLI_Device_Touchscreen")) + " · " + DevText("pen", L.Get("CLI_Device_Pen")) + " · " + DevText("touchpad", L.Get("CLI_Device_Touchpad")));
            Line(L.Get("CLI_Label_Posture"), Display.TabletPosture() ? L.Get("CLI_Posture_Tablet") : L.Get("CLI_Posture_Laptop"));
        }

        static string DevText(string kind, string label)
        {
            var d = Hid.Find(kind);
            return label + " " + (d.Found ? OnOff(d.Enabled) : C.Dim("–"));
        }

        static string RaplText(Dictionary<string, double> r)
        {
            Func<string, double> g = k => { double v; return r.TryGetValue("RAPL_Package0_" + k, out v) ? v / 1000 : double.NaN; };
            return L.F("CLI_PowerSoc", C.Bold(F(g("PKG"), 1) + " W")) + C.Dim(L.F("CLI_PowerBreakdown", F(g("PP0"), 1), F(g("PP1"), 1), F(g("DRAM"), 1)));
        }
        static string MemText(double used, double total, double commit, double limit, double pfPct, double pages)
        {
            double pct = used / total * 100;
            string u = L.F("CLI_MemoryUsed", F(used, 1), F(total, 1), F(pct, 0));
            return (pct >= 90 ? C.Red(u) : pct >= 80 ? C.Yellow(u) : C.Bold(u))
                + C.Dim(L.F("CLI_MemoryDetails", F(commit, 1), F(limit, 0), F(pfPct, 0), F(pages, 0)));
        }

        static string TempText(Dictionary<string, double> t)
        {
            if (t.Count == 0) return "–";
            double max = t.Values.Max() / 10 - 273.15;
            string s = F(max, 0) + " °C";
            return max >= 90 ? C.Red(s) : max >= 75 ? C.Yellow(s) : s;
        }

        // ------------------------------------------------------------------ Prozess-Messung

        static string Bar(double pct, int w)
        {
            int n = (int)Math.Round(Math.Max(0, Math.Min(100, pct)) / 100 * w);
            string s = new string('█', n) + new string('░', w - n);
            return pct >= 80 ? C.Red(s) : pct >= 50 ? C.Yellow(s) : C.Green(s);
        }

        static string ProcHeader() { return C.Dim(" " + L.PadRight(L.Get("CLI_ProcsHeaderName"), 28) + L.PadLeft(L.Get("CLI_ProcsHeaderCount"), 4) + L.PadLeft(L.Get("CLI_ProcsHeaderCpu"), 8) + L.PadLeft(L.Get("CLI_ProcsHeaderGpu"), 8) + L.PadLeft(L.Get("CLI_ProcsHeaderRam"), 9) + L.PadLeft(L.Get("CLI_ProcsHeaderWatt"), 8)); }
        static string ProcLine(ProcRow r)
        {
            string name = r.Name.Length > 27 ? r.Name.Substring(0, 26) + "…" : r.Name;
            return " " + name.PadRight(28) + r.Count.ToString().PadLeft(4) + F(r.Cpu, 1).PadLeft(8) + F(r.Gpu, 1).PadLeft(8)
                + r.MemMB.ToString("N0", CultureInfo.CurrentCulture).PadLeft(9) + F(r.Watt, 2).PadLeft(8);
        }

        static void Top(string arg)
        {
            int n = 15; if (arg != null) int.TryParse(arg, out n);
            using (var s = new Sampler())
            {
                Thread.Sleep(1000); s.Sample();
                Console.WriteLine(" CPU " + F(s.CpuUtil, 0) + " % · GPU " + F(s.GpuTotal, 0) + " % · " + (s.Rapl.Count > 0 ? RaplText(s.Rapl) : ""));
                Console.WriteLine(ProcHeader());
                foreach (var r in s.Rows.OrderByDescending(x => x.Cpu + x.Gpu).ThenByDescending(x => x.MemMB).Take(n)) Console.WriteLine(ProcLine(r));
            }
        }

        // ------------------------------------------------------------------ Live-Monitor
        static void Live(string arg)
        {
            if (Console.IsOutputRedirected) { Top(null); return; }
            double interval = 1.5;
            if (arg != null) double.TryParse(arg.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out interval);
            interval = Math.Max(0.5, interval);
            bool drv = EnergyDrv.Available();
            int sort = 0; // 0 Watt, 1 CPU, 2 RAM
            string msg = "";
            Console.CursorVisible = false;
            Console.CancelKeyPress += (o, e) => { Console.CursorVisible = true; Console.Write("\x1b[0m"); };
            Console.Clear();
            try
            {
                using (var s = new Sampler())
                {
                    while (true)
                    {
                        // warten, dabei Tasten verarbeiten
                        var until = DateTime.UtcNow.AddSeconds(interval);
                        bool quit = false, redraw = false;
                        while (DateTime.UtcNow < until && !redraw)
                        {
                            while (Console.KeyAvailable)
                            {
                                var k = Console.ReadKey(true);
                                char ch = char.ToLowerInvariant(k.KeyChar);
                                if (ch == 'q' || k.Key == ConsoleKey.Escape) { quit = true; break; }
                                msg = LiveKey(ch, drv, ref sort);
                                redraw = msg != null;
                                if (msg == null) msg = "";
                            }
                            if (quit) break;
                            Thread.Sleep(40);
                        }
                        if (quit) break;
                        s.Sample();
                        DrawLive(s, drv, sort, msg);
                    }
                }
            }
            finally { Console.CursorVisible = true; Console.Clear(); }
        }

        static string LiveKey(char ch, bool drv, ref int sort)
        {
            try
            {
                switch (ch)
                {
                    case '1': SetMode(PerfMode.Quiet, true); return L.Get("CLI_LiveModeQuiet");
                    case '2': SetMode(PerfMode.Balanced, true); return L.Get("CLI_LiveModeBalanced");
                    case '3': SetMode(PerfMode.Performance, true); return L.Get("CLI_LiveModePerformance");
                    case 'c':
                        {
                            var m = Lenovo.GetChargeMode();
                            var n = m == ChargeMode.Normal ? ChargeMode.Conservation : m == ChargeMode.Conservation ? ChargeMode.Rapid : ChargeMode.Normal;
                            Lenovo.SetChargeMode(n); return L.F("CLI_LiveChargeMode", ChargeName(n));
                        }
                    case 'h':
                        {
                            string dev = Display.InternalDevice(); var rates = Display.Rates(dev);
                            int cur = Display.Current(dev).dmDisplayFrequency;
                            int next = cur == rates.Max() ? rates.Min() : rates.Max();
                            Display.SetRate(dev, next); return L.F("CLI_LiveDisplay", next);
                        }
                    case 'k':
                        {
                            int t = Lenovo.KbdType(); int l = Lenovo.GetKbd(t);
                            int n = (l + 1) % (Lenovo.KbdMax(t) + 1); Lenovo.SetKbd(t, n);
                            return L.F("CLI_LiveKeyboard", Lenovo.KbdName(t, n));
                        }
                    case 'f': { bool v = !Lenovo.GetFnLock(); Lenovo.SetFnLock(v); return L.F("CLI_LiveFnLock", v ? L.Get("CLI_On") : L.Get("CLI_Off")); }
                    case 't':
                        {
                            var d = Hid.Find("touch");
                            int rc = Elevate(new[] { "touch", d.Enabled ? "off" : "on" });
                            return rc == 0 ? L.Get("CLI_LiveTouchToggled") : L.Get("CLI_LiveTouchCancelled");
                        }
                    case 's': sort = (sort + 1) % 3; return L.F("CLI_LiveSort", new[] { L.Get("CLI_Sort_Watt"), "CPU", "RAM" }[sort]);
                }
            }
            catch (Exception e) { return L.Get("Error_Prefix") + e.Message; }
            return null;
        }

        static void DrawLive(Sampler s, bool drv, int sort, string msg)
        {
            int w = Math.Max(60, Console.WindowWidth - 1), h = Math.Max(15, Console.WindowHeight);
            var lines = new List<string>();
            var b = BatteryInfo.Read();
            lines.Add(C.Bold(" " + L.Get("CLI_LiveTitle")) + C.Dim("  " + DateTime.Now.ToString("HH:mm:ss") + L.Get("CLI_LiveHint")));
            lines.Add(C.Dim(" " + new string('─', Math.Min(w - 2, 96))));
            lines.Add(" " + C.Dim(L.PadRight(L.Get("CLI_Label_Battery"), 9)) + BatteryLine(b));
            if (s.Rapl.Count > 0) lines.Add(" " + C.Dim(L.PadRight(L.Get("CLI_Label_Power"), 9)) + RaplText(s.Rapl));
            lines.Add(" " + C.Dim(L.PadRight("CPU", 9)) + Bar(s.CpuUtil, 20) + " " + F(s.CpuUtil, 0).PadLeft(3) + " % · " + F(s.GHz, 1) + " GHz · " + (double.IsNaN(s.TempMax) ? "–" : F(s.TempMax, 0) + " °C"));
            lines.Add(" " + C.Dim(L.PadRight("GPU", 9)) + Bar(s.GpuTotal, 20) + " " + F(s.GpuTotal, 0).PadLeft(3) + " %");
            lines.Add(" " + C.Dim(L.PadRight("RAM", 9)) + Bar(s.MemUsedGB / s.MemTotalGB * 100, 20) + " " + MemText(s.MemUsedGB, s.MemTotalGB, s.CommitGB, s.CommitLimitGB, s.PageFilePct, s.PagesPerSec));
            string mode = drv ? Try(() => ModeName(Lenovo.GetPerfMode()), "?") + L.F("CLI_LiveChargePiece", Try(() => ChargeName(Lenovo.GetChargeMode()), "?")) : "–";
            string dev = Display.InternalDevice();
            lines.Add(" " + C.Dim(L.PadRight(L.Get("CLI_Label_Mode"), 9)) + C.Bold(mode) + " · Win " + WinPower.OverlayName(WinPower.GetOverlay()) + (dev != null ? " · " + Display.Current(dev).dmDisplayFrequency + " Hz" : ""));
            lines.Add(" " + C.Dim(new string('─', Math.Min(w - 2, 96))));
            lines.Add(ProcHeader());
            IEnumerable<ProcRow> rows = sort == 0 ? s.Rows.OrderByDescending(x => x.Watt).ThenByDescending(x => x.Cpu)
                : sort == 1 ? s.Rows.OrderByDescending(x => x.Cpu) : s.Rows.OrderByDescending(x => x.MemMB);
            int room = h - lines.Count - 2;
            foreach (var r in rows.Take(Math.Max(3, room))) lines.Add(ProcLine(r));
            lines.Add(C.Dim(L.Get("CLI_LiveWattFootnote")) + (string.IsNullOrEmpty(msg) ? "" : "   " + C.Cyan(msg)));

            var sb = new StringBuilder("\x1b[H");
            foreach (var l in lines.Take(h - 1)) sb.Append(l).Append("\x1b[K\n");
            sb.Append("\x1b[J");
            Console.Write(sb.ToString());
        }

        // ------------------------------------------------------------------ Apps (SRUM)
        static void Apps(string[] rest)
        {
            double hours = 24; bool batOnly = false, tsv = false;
            foreach (var r in rest)
            {
                if (r == "--akku" || r == "--battery") batOnly = true;
                else if (r == "--tsv") tsv = true;
                else double.TryParse(r.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out hours);
            }
            RequireAdmin();
            string csv = Path.Combine(Path.GetTempPath(), "yoga-srum.csv");
            if (File.Exists(csv)) File.Delete(csv);
            var psi = new ProcessStartInfo("powercfg.exe", "/srumutil /output " + Quote(csv) + " /csv");
            psi.UseShellExecute = false; psi.CreateNoWindow = true; psi.RedirectStandardOutput = true;
            var p = Process.Start(psi); p.StandardOutput.ReadToEnd(); p.WaitForExit();
            if (!File.Exists(csv)) throw new Exception(L.Get("Error_SrumNoData"));

            var since = DateTime.UtcNow.AddHours(-hours);
            var agg = new Dictionary<string, double[]>(StringComparer.OrdinalIgnoreCase); // total, cpu, display, net, disk, other
            DateTime first = DateTime.MaxValue, lastTs = DateTime.MinValue;
            using (var rd = new StreamReader(csv, Encoding.UTF8))
            {
                string[] hdr = rd.ReadLine().Split(',').Select(x => x.Trim()).ToArray();
                Func<string, int> col = n => Array.IndexOf(hdr, n);
                int cTs = col("TimeStamp"), cBat = col("OnBattery"), cTot = col("TotalEnergyConsumption"), cCpu = col("CPUEnergyConsumption"),
                    cDisp = col("DisplayEnergyConsumption"), cNet = col("NetworkEnergyConsumption"), cDisk = col("DiskEnergyConsumption");
                if (cTs < 0 || cTot < 0) throw new Exception(L.Get("Error_UnknownSrumFormat"));
                string line;
                while ((line = rd.ReadLine()) != null)
                {
                    var f = line.Split(',');
                    if (f.Length < hdr.Length) continue;
                    int extra = f.Length - hdr.Length; // Kommas im AppId-Pfad
                    Func<int, string> get = i => (i == 0 ? string.Join(",", f, 0, extra + 1) : f[i + extra]).Trim();
                    DateTime ts;
                    if (!DateTime.TryParse(get(cTs), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out ts)) continue;
                    if (ts < since) continue;
                    if (batOnly && !get(cBat).Equals("TRUE", StringComparison.OrdinalIgnoreCase)) continue;
                    Func<int, double> num = i => { double v; return i >= 0 && double.TryParse(get(i), NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : 0; };
                    double tot = num(cTot); if (tot <= 0) continue;
                    string app = ShortApp(get(0));
                    double[] a;
                    if (!agg.TryGetValue(app, out a)) agg[app] = a = new double[6];
                    double cpu = num(cCpu), disp = num(cDisp), net = num(cNet), disk = num(cDisk);
                    a[0] += tot; a[1] += cpu; a[2] += disp; a[3] += net; a[4] += disk; a[5] += Math.Max(0, tot - cpu - disp - net - disk);
                    if (ts < first) first = ts; if (ts > lastTs) lastTs = ts;
                }
            }
            try { File.Delete(csv); } catch { }
            // EMI_RAPL_* sind Hardware-Messzähler, keine Apps
            var hw = agg.Where(x => x.Key.StartsWith("EMI_", StringComparison.OrdinalIgnoreCase)).ToDictionary(x => x.Key.Replace("EMI_RAPL_Package0_", ""), x => x.Value[0]);
            foreach (var k in agg.Keys.Where(x => x.StartsWith("EMI_", StringComparison.OrdinalIgnoreCase)).ToList()) agg.Remove(k);
            double sum = agg.Values.Sum(x => x[0]);
            if (tsv)
            {
                var inv = CultureInfo.InvariantCulture;
                foreach (var kv in hw) Console.WriteLine("HW\t" + kv.Key + "\t" + (kv.Value / 3.6e6).ToString("0.###", inv));
                if (lastTs > first) Console.WriteLine("SPAN\t" + (lastTs - first).TotalHours.ToString("0.##", inv));
                foreach (var kv in agg.OrderByDescending(x => x.Value[0]).Take(40))
                    Console.WriteLine("APP\t" + kv.Key + "\t" + (kv.Value[0] / 3.6e6).ToString("0.####", inv) + "\t" + string.Join("\t", kv.Value.Skip(1).Select(v => (kv.Value[0] > 0 ? v / kv.Value[0] : 0).ToString("0.###", inv))));
                return;
            }
            if (sum <= 0) { Console.WriteLine(L.Get("CLI_AppsNoData")); return; }
            Console.WriteLine(C.Bold(" " + L.Get("CLI_AppsTitle")) + C.Dim(L.F("CLI_AppsSubLast", F(hours, 0)) + (batOnly ? L.Get("CLI_AppsSubBatteryOnly") : "") + L.Get("CLI_AppsSubSource")));
            if (hw.Count > 0)
            {
                Func<string, string> hv = k => { double v; return hw.TryGetValue(k, out v) ? F(v / 3.6e6, 1) + " Wh" : "–"; };
                double pkg; double avg = hw.TryGetValue("PKG", out pkg) && lastTs > first ? pkg / 1000 / (lastTs - first).TotalSeconds : double.NaN;
                Console.WriteLine(" " + C.Dim(L.Get("CLI_AppsMeasured")) + "  SoC " + C.Bold(hv("PKG")) + C.Dim(L.F("CLI_AppsMeasuredBreakdown", hv("PP0"), hv("DRAM")))
                    + (double.IsNaN(avg) ? "" : C.Dim(L.F("CLI_AppsAvg", F(avg, 1), F((lastTs - first).TotalHours, 0)))));
            }
            Console.WriteLine(C.Dim(" " + L.PadRight(L.Get("CLI_AppsColApp"), 34) + L.PadLeft(L.Get("CLI_AppsColShare"), 8) + L.PadLeft(L.Get("CLI_AppsColWh"), 8) + L.Get("CLI_AppsColParts")));
            foreach (var kv in agg.OrderByDescending(x => x.Value[0]).Take(25))
            {
                var a = kv.Value; double pct = a[0] / sum * 100;
                string name = kv.Key.Length > 33 ? kv.Key.Substring(0, 32) + "…" : kv.Key;
                Func<double, string> part = v => (a[0] > 0 ? (v / a[0] * 100).ToString("0", CultureInfo.CurrentCulture) : "0").PadLeft(5);
                Console.WriteLine(" " + name.PadRight(34) + (F(pct, 1) + " %").PadLeft(8) + F(a[0] / 3.6e6, 2).PadLeft(8) + " " + part(a[1]) + part(a[2]) + part(a[3]) + part(a[4]) + part(a[5]));
            }
            Console.WriteLine(C.Dim(L.F("CLI_AppsFooter", F(sum / 3.6e6, 1))));
        }

        static string ShortApp(string id)
        {
            if (string.IsNullOrEmpty(id)) return L.Get("CLI_AppUnknown");
            int bs = id.LastIndexOf('\\');
            if (bs >= 0) id = id.Substring(bs + 1);
            int dbl = id.IndexOf("__");
            if (dbl > 0 && id.IndexOf('_') < dbl) id = id.Substring(0, id.IndexOf('_')); // Paketname
            if (id.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) id = id.Substring(0, id.Length - 4);
            if (id == "Unknown") return L.Get("CLI_AppUnassigned");
            return id;
        }

        // ------------------------------------------------------------------ Akku
        static void Battery(string[] rest)
        {
            if (rest.Any(x => x == "--report"))
            {
                string f = Path.Combine(Path.GetTempPath(), "yoga-akkubericht.html");
                var psi = new ProcessStartInfo("powercfg.exe", "/batteryreport /output " + Quote(f)) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true };
                var p = Process.Start(psi); p.StandardOutput.ReadToEnd(); p.WaitForExit();
                if (File.Exists(f)) { Process.Start(f); Console.WriteLine(L.F("CLI_BatteryReportOpened", f)); }
                else Console.WriteLine(L.Get("CLI_BatteryReportFailed"));
                return;
            }
            var b = BatteryInfo.Read();
            if (!b.Present) { Console.WriteLine(L.Get("CLI_NoBatteryFound")); return; }
            Line(L.Get("CLI_Label_Charge"), BatteryLine(b));
            Line(L.Get("CLI_Label_Capacity"), L.F("CLI_BatteryCapacityLine", F(b.Remaining / 1000.0, 1), F(b.FullCharged / 1000.0, 1)));
            Line(L.Get("CLI_Label_Health"), L.F("CLI_BatteryHealthLine", Bar(b.Health, 20), F(b.Health, 1), F(b.Designed / 1000.0, 1)));
            Line(L.Get("CLI_Label_Cycles"), b.CycleCount.ToString());
            Line(L.Get("CLI_Label_Voltage"), F(b.Voltage / 1000.0, 2) + " V" + (double.IsNaN(b.TempC) ? "" : " · " + F(b.TempC, 1) + " °C"));
            Line(L.Get("CLI_Label_Model"), (b.Maker + " " + b.Name).Trim());
            if (EnergyDrv.Available()) Line(L.Get("CLI_Label_ChargeMode"), Try(() => ChargeName(Lenovo.GetChargeMode()), "?"));
            Console.WriteLine(C.Dim(L.Get("CLI_BatteryTip")));
        }

        // ------------------------------------------------------------------ Energie-Einstellungen
        static PerfMode ParseMode(string s)
        {
            switch (s)
            {
                case "spar": case "sparen": case "eco": case "akku": case "quiet": case "leise": case "1": return PerfMode.Quiet;
                case "auto": case "intelligent": case "ausgeglichen": case "balanced": case "normal": case "2": return PerfMode.Balanced;
                case "max": case "leistung": case "extrem": case "performance": case "perf": case "3": return PerfMode.Performance;
            }
            throw new Exception(L.F("Error_ModeUnknown", s));
        }

        static void SetMode(PerfMode m, bool alsoWindows)
        {
            Lenovo.SetPerfMode(m);
            if (alsoWindows) WinPower.SetOverlay(m == PerfMode.Quiet ? WinPower.Efficiency : m == PerfMode.Performance ? WinPower.BestPerf : WinPower.Balanced);
        }

        static void Mode(string[] rest)
        {
            bool onlyLenovo = rest.Any(x => x == "--nur-lenovo" || x == "--lenovo-only");
            var arg = rest.FirstOrDefault(x => !x.StartsWith("--"));
            if (arg != null)
            {
                SetMode(ParseMode(arg.ToLowerInvariant()), !onlyLenovo);
                Thread.Sleep(150);
            }
            Line(L.Get("CLI_Label_LenovoMode"), C.Bold(ModeName(Lenovo.GetPerfMode())));
            Line(L.Get("CLI_Label_Windows"), WinPower.OverlayName(WinPower.GetOverlay()));
            if (arg == null) Console.WriteLine(C.Dim(L.Get("CLI_ModeUsageHint")));
        }

        static void WinMode(string arg)
        {
            if (arg != null)
            {
                Guid g;
                if (arg.StartsWith("eff") || arg == "spar") g = WinPower.Efficiency;
                else if (arg.StartsWith("leist") || arg == "max" || arg.StartsWith("perf")) g = WinPower.BestPerf;
                else if (arg.StartsWith("aus") || arg == "auto" || arg == "balanced") g = WinPower.Balanced;
                else throw new Exception(L.Get("Error_WinModeUsage"));
                WinPower.SetOverlay(g);
            }
            Line(L.Get("CLI_Label_Windows"), WinPower.OverlayName(WinPower.GetOverlay()));
        }

        static void Charge(string arg)
        {
            if (arg != null)
            {
                ChargeMode m;
                if (arg.StartsWith("schon") || arg.StartsWith("cons") || arg == "80" || arg == "erhalt") m = ChargeMode.Conservation;
                else if (arg.StartsWith("schnell") || arg.StartsWith("rapid") || arg == "turbo") m = ChargeMode.Rapid;
                else if (arg == "normal" || arg == "standard") m = ChargeMode.Normal;
                else throw new Exception(L.Get("Error_ChargeUsage"));
                Lenovo.SetChargeMode(m);
                Thread.Sleep(300);
            }
            Line(L.Get("CLI_Label_ChargeMode"), C.Bold(ChargeName(Lenovo.GetChargeMode())));
            if (arg == null) Console.WriteLine(C.Dim(L.Get("CLI_ChargeUsageHint")));
        }

        static string BoostName(int v)
        {
            switch (v)
            {
                case 0: return L.Get("CLI_Boost_Off");
                case 1: return L.Get("CLI_Boost_On");
                case 2: return L.Get("CLI_Boost_Aggressive");
                case 3: return L.Get("CLI_Boost_Efficient");
                case 4: return L.Get("CLI_Boost_EfficientAggressive");
                case 5: return L.Get("CLI_Boost_AggressiveGuaranteed");
                case 6: return L.Get("CLI_Boost_EfficientAggressiveGuaranteed");
                default: return "?";
            }
        }

        static IEnumerable<bool> Targets(string[] rest)
        {
            bool ac = rest.Contains("--ac"), dc = rest.Contains("--dc");
            if (!ac && !dc) { ac = dc = true; }
            if (ac) yield return true;
            if (dc) yield return false;
        }

        static void Boost(string[] rest)
        {
            var arg = rest.FirstOrDefault(x => !x.StartsWith("--"));
            if (arg != null)
            {
                uint v;
                switch (arg.ToLowerInvariant())
                {
                    case "aus": case "off": case "0": v = 0; break;
                    case "an": case "on": case "1": v = 1; break;
                    case "aggressiv": case "aggressive": case "2": v = 2; break;
                    case "effizient": case "efficient": case "eff": case "3": v = 3; break;
                    default: throw new Exception(L.Get("Error_BoostUsage"));
                }
                foreach (bool ac in Targets(rest)) WinPower.WriteValue(WinPower.SetBoost, ac, v);
            }
            Line(L.Get("CLI_Label_CpuTurbo"), L.F("CLI_CpuTurboLine", BoostName((int)WinPower.ReadValue(WinPower.SetBoost, true)), BoostName((int)WinPower.ReadValue(WinPower.SetBoost, false))));
            if (arg == null) Console.WriteLine(C.Dim(L.Get("CLI_BoostHint")));
        }

        static void CpuMax(string[] rest)
        {
            var arg = rest.FirstOrDefault(x => !x.StartsWith("--"));
            if (arg != null)
            {
                uint v;
                if (!uint.TryParse(arg.TrimEnd('%'), out v) || v < 5 || v > 100) throw new Exception(L.Get("Error_CpuMaxRange"));
                foreach (bool ac in Targets(rest)) WinPower.WriteValue(WinPower.SetMaxState, ac, v);
            }
            Line(L.Get("CLI_Label_CpuMax"), L.F("CLI_CpuTurboLine", WinPower.ReadValue(WinPower.SetMaxState, true) + " %", WinPower.ReadValue(WinPower.SetMaxState, false) + " %"));
        }

        static void Plan(string[] rest)
        {
            var list = WinPower.Schemes(); var act = WinPower.ActiveScheme();
            if (rest.Length > 0)
            {
                string q = string.Join(" ", rest); int idx;
                var hit = int.TryParse(q, out idx) && idx >= 1 && idx <= list.Count ? list[idx - 1]
                    : list.FirstOrDefault(x => x.Value.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
                if (hit.Key == Guid.Empty) throw new Exception(L.F("Error_PlanNotFound", q));
                WinPower.SetActiveScheme(hit.Key); act = hit.Key;
            }
            for (int i = 0; i < list.Count; i++)
                Console.WriteLine(" " + (list[i].Key == act ? C.Green("●") : " ") + " " + (i + 1) + "  " + list[i].Value + C.Dim("  " + list[i].Key));
        }

        // ------------------------------------------------------------------ Yoga-Hardware
        static bool? ParseOnOff(string s)
        {
            if (s == null) return null;
            if (s == "an" || s == "ein" || s == "on" || s == "1" || s == "true") return true;
            if (s == "aus" || s == "off" || s == "0" || s == "false") return false;
            throw new Exception(L.Get("Error_OnOffExpected"));
        }

        static void Device(string kind, string arg)
        {
            string label = kind == "touch" ? L.Get("CLI_Device_Touchscreen") : kind == "pen" ? L.Get("CLI_Device_Pen") : L.Get("CLI_Device_Touchpad");
            var d = Hid.Find(kind);
            if (!d.Found) { Console.WriteLine(L.F("CLI_Device_NotFound", label)); return; }
            bool? want = arg == "umschalten" || arg == "toggle" ? !d.Enabled : ParseOnOff(arg);
            if (want.HasValue && want.Value != d.Enabled)
            {
                RequireAdmin();
                var psi = new ProcessStartInfo("pnputil.exe", (want.Value ? "/enable-device " : "/disable-device ") + Quote(d.InstanceId));
                psi.UseShellExecute = false; psi.CreateNoWindow = true; psi.RedirectStandardOutput = true;
                var p = Process.Start(psi); string o = p.StandardOutput.ReadToEnd(); p.WaitForExit();
                if (p.ExitCode != 0 && p.ExitCode != 3010) throw new Exception("pnputil: " + o.Trim());
                d = Hid.Find(kind);
            }
            Line(label, OnOff(d.Enabled) + C.Dim("  " + d.Name));
        }

        static void FnLock(string arg)
        {
            var v = ParseOnOff(arg);
            if (v.HasValue) Lenovo.SetFnLock(v.Value);
            Line("Fn-Lock", OnOff(Lenovo.GetFnLock()));
        }

        static void Usb(string arg)
        {
            var v = ParseOnOff(arg);
            if (v.HasValue) Lenovo.SetUsbCharge(v.Value);
            Line(L.Get("CLI_Label_UsbCharging"), L.F("CLI_UsbLine", OnOff(Lenovo.GetUsbCharge())));
        }

        static void Kbd(string arg)
        {
            int t = Lenovo.KbdType();
            if (t == 0) { Console.WriteLine(L.Get("Error_NoKeyboardBacklight")); return; }
            if (arg != null)
            {
                int lvl;
                if (arg == "aus" || arg == "off") lvl = 0;
                else if (arg == "niedrig" || arg == "low" || arg == "an" || arg == "on") lvl = 1;
                else if (arg == "hoch" || arg == "high") lvl = Math.Min(2, Lenovo.KbdMax(t));
                else if (arg == "auto") { if (t != 3) throw new Exception(L.Get("Error_AutoNotSupported")); lvl = 3; }
                else if (!int.TryParse(arg, out lvl) || lvl < 0 || lvl > Lenovo.KbdMax(t)) throw new Exception(L.Get("Error_KbdUsage") + (t == 3 ? " | auto" : ""));
                Lenovo.SetKbd(t, lvl);
            }
            Line(L.Get("CLI_Label_Keyboard"), L.F("CLI_BacklightLine", C.Bold(Lenovo.KbdName(t, Lenovo.GetKbd(t)))));
        }

        static void Hz(string arg)
        {
            string dev = Display.InternalDevice();
            if (dev == null) throw new Exception(L.Get("Error_NoDisplay"));
            var rates = Display.Rates(dev);
            if (arg != null)
            {
                int hz;
                if (arg == "max") hz = rates.Max();
                else if (arg == "min") hz = rates.Min();
                else if (!int.TryParse(arg, out hz)) throw new Exception(L.Get("Error_HzUsage"));
                if (!rates.Contains(hz)) throw new Exception(L.F("Error_HzNotAvailable", hz, string.Join("/", rates)));
                Display.SetRate(dev, hz);
            }
            Line(L.Get("CLI_Label_Display"), C.Bold(Display.Current(dev).dmDisplayFrequency + " Hz") + C.Dim(L.F("CLI_HzAvailable", string.Join(" / ", rates))));
        }

        static int GetBrightness()
        {
            using (var s = new System.Management.ManagementObjectSearcher(@"root\WMI", "SELECT CurrentBrightness FROM WmiMonitorBrightness"))
                foreach (System.Management.ManagementObject o in s.Get()) return Convert.ToInt32(o["CurrentBrightness"]);
            return -1;
        }

        static void Bright(string arg)
        {
            if (arg != null)
            {
                int v;
                if (!int.TryParse(arg.TrimEnd('%'), out v) || v < 0 || v > 100) throw new Exception(L.Get("Error_BrightnessRange"));
                using (var s = new System.Management.ManagementObjectSearcher(@"root\WMI", "SELECT * FROM WmiMonitorBrightnessMethods"))
                    foreach (System.Management.ManagementObject o in s.Get()) o.InvokeMethod("WmiSetBrightness", new object[] { 1u, (byte)v });
                Thread.Sleep(200);
            }
            Line(L.Get("CLI_Label_Brightness"), GetBrightness() + " %");
        }
    }
}
