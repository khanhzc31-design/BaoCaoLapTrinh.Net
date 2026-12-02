using System;
using System.Windows.Forms;
using ProjectName.GUI;

namespace ProjectName
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
