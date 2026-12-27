// Localization: resource access and language selection (YOGA_LANG > system UI > English).
using System;
using System.Globalization;
using System.Resources;
using System.Threading;

namespace YogaTool
{
    internal static class Strings
    {
        internal static readonly ResourceManager ResourceManager =
            new ResourceManager("YogaTool.Resources.Strings", typeof(Strings).Assembly);
    }

    internal static class L
    {
        public static string Get(string key)
        {
            return Strings.ResourceManager.GetString(key, Thread.CurrentThread.CurrentUICulture) ?? key;
        }

        public static string F(string key, params object[] args)
        {
            return string.Format(Thread.CurrentThread.CurrentCulture, Get(key), args);
        }

        // Display-width padding so CJK labels line up in terminal columns.
        static bool IsWide(char c)
        {
            return (c >= 0x1100 && c <= 0x115F) || (c >= 0x2E80 && c <= 0xA4CF && c != 0x303F) ||
                   (c >= 0xAC00 && c <= 0xD7A3) || (c >= 0xF900 && c <= 0xFAFF) ||
                   (c >= 0xFE30 && c <= 0xFE6F) || (c >= 0xFF00 && c <= 0xFF60) || (c >= 0xFFE0 && c <= 0xFFE6);
        }

        public static int Width(string s)
        {
            int w = 0;
            foreach (char c in s) w += IsWide(c) ? 2 : 1;
            return w;
        }

        public static string PadRight(string s, int width)
        {
            int w = Width(s);
            return w >= width ? s : s + new string(' ', width - w);
        }

        public static string PadLeft(string s, int width)
        {
            int w = Width(s);
            return w >= width ? s : new string(' ', width - w) + s;
        }
    }

    internal static class Lang
    {
        public const string English = "en";
        public const string Chinese = "zh-Hans";
        public const string German = "de";

        // Returns the resolved language, or null when YOGA_LANG is not set.
        // Supported values: en, zh-Hans, de. Anything else falls back to English.
        public static string FromEnvironment()
        {
            string value = Environment.GetEnvironmentVariable("YOGA_LANG");
            if (string.IsNullOrWhiteSpace(value)) return null;
            value = value.Trim();
            if (value.Equals(English, StringComparison.OrdinalIgnoreCase)) return English;
            if (value.Equals(Chinese, StringComparison.OrdinalIgnoreCase)) return Chinese;
            if (value.Equals(German, StringComparison.OrdinalIgnoreCase)) return German;
            return English;
        }

        public static string FromCulture(CultureInfo culture)
        {
            if (culture == null) return English;
            string name = culture.Name ?? "";
            if (name.Equals("zh-Hans", StringComparison.OrdinalIgnoreCase) ||
                name.Equals("zh-CN", StringComparison.OrdinalIgnoreCase) ||
                name.StartsWith("zh-CN-", StringComparison.OrdinalIgnoreCase) ||
                name.Equals("zh-SG", StringComparison.OrdinalIgnoreCase)) return Chinese;
            if (name.Equals(German, StringComparison.OrdinalIgnoreCase) ||
                name.StartsWith("de-", StringComparison.OrdinalIgnoreCase)) return German;
            if (name.Equals(English, StringComparison.OrdinalIgnoreCase) ||
                name.StartsWith("en-", StringComparison.OrdinalIgnoreCase)) return English;
            return English;
        }

        public static string SystemUi()
        {
            return FromCulture(CultureInfo.InstalledUICulture);
        }

        // The CLI defaults to English unless YOGA_LANG is set explicitly.
        public static string ForCli() { return FromEnvironment() ?? English; }

        // The GUI follows YOGA_LANG, then the system UI language, then English.
        public static string ForUi() { return FromEnvironment() ?? SystemUi(); }

        public static void Apply(string lang)
        {
            string code = lang == Chinese || lang == German || lang == English ? lang : English;
            var ci = new CultureInfo(code);
            Thread.CurrentThread.CurrentUICulture = ci;
            Thread.CurrentThread.CurrentCulture = ci;
            CultureInfo.DefaultThreadCurrentUICulture = ci;
            CultureInfo.DefaultThreadCurrentCulture = ci;
        }
    }
}