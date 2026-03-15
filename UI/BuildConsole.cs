namespace AIStudio.UI
{

using System;
using System.Diagnostics;
using System.Windows.Forms;

public class BuildConsole : Form
{

    TextBox output = new TextBox();
    Button build = new Button();

    public BuildConsole()
    {

        Text = "Build Console";

        Width = 800;
        Height = 400;

        output.Multiline = true;
        output.Dock = DockStyle.Fill;

        build.Text = "Build";
        build.Dock = DockStyle.Bottom;

        build.Click += (s,e)=>{

            var p = new Process();

            p.StartInfo.FileName = "dotnet";
            p.StartInfo.Arguments = "build";
            p.StartInfo.RedirectStandardOutput = true;
            p.StartInfo.UseShellExecute = false;

            p.Start();

            output.Text = p.StandardOutput.ReadToEnd();

        };

        Controls.Add(output);
        Controls.Add(build);
    }
}

}