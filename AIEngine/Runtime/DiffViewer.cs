namespace AIStudio.AIEngine
{

using System;
using System.Windows.Forms;

public class DiffViewer : Form
{

    TextBox diff = new TextBox();

    public DiffViewer(string content)
    {

        Text = "Diff Viewer";

        Width = 800;
        Height = 600;

        diff.Multiline = true;
        diff.ScrollBars = ScrollBars.Both;
        diff.Dock = DockStyle.Fill;

        diff.Text = content;

        Controls.Add(diff);
    }
}

}