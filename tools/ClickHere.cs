using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

internal static class Launcher
{
    [STAThread]
    private static int Main()
    {
        string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app");
        string executable = Path.Combine(folder, "nokéxocolex.exe");
        try
        {
            if (!File.Exists(executable))
                throw new FileNotFoundException("Extraia o ZIP inteiro e mantenha a pasta app ao lado deste arquivo.");
            Process.Start(new ProcessStartInfo(executable) { WorkingDirectory = folder });
            return 0;
        }
        catch (Exception error)
        {
            MessageBox.Show(error.Message, "nokéxocolex", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}
