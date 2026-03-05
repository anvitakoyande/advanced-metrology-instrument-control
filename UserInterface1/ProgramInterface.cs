using System;
using System.Windows.Forms;

namespace SMU_UI
{
    internal static class ProgramInterface
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
