using OpenSilver.Simulator;
using System;

namespace ElsoProba.Simulator
{
    internal static class Startup
    {
        [STAThread]
        static int Main(string[] args)
        {
            return SimulatorLauncher.Start<App>();
        }
    }
}
