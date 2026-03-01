using System;
using System.Collections.Generic;
using MahApps.Metro;
using MahApps.Metro.Theming;

namespace Laan.Tools.Tail
{
    public class ConfigAppearance
    {
        public ConfigAppearance()
        {
            Theme = MahAppsLibraryThemeProvider.DefaultInstance;
            AccentColor = "Blue";
            FontFamily = "Consolas";
            FontSize = 12;
        }

        public MahAppsLibraryThemeProvider Theme { get; set; }
        public string AccentColor { get; set; }
        public string FontFamily { get; set; }
        public int FontSize { get; set; }
    }
}
