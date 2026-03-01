using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace Laan.Tools.Tail
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
    }

    public class EntryPoint
    {
        [STAThread]
        public static void Main()
        {
            var app = new App();
            app.Run();
        }
    }
}
