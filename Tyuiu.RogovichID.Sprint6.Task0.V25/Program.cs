using Tyuiu.RogovichID.Sprint6.Task0.V25;

namespace Tyuiu.RogovichID.Sprint6.Task0.V25
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain());
        }
    }
}