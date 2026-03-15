using System;
using System.Windows.Forms;

namespace AIStudio.Panels
{
    public class DebugConsole : UserControl
    {
        TextBox console;

        public DebugConsole()
        {
            console = new TextBox();

            console.Multiline = true;
            console.Dock = DockStyle.Fill;
            console.ScrollBars = ScrollBars.Vertical;

            Controls.Add(console);
        }

        public void Log(string msg)
        {
            console.AppendText(msg + Environment.NewLine);
        }
    }
}