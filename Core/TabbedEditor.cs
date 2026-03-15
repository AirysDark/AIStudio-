namespace AIStudio.Core
{

using System;
using System.IO;
using System.Windows.Forms;

public class TabbedEditor : Form
{

    TabControl tabs = new TabControl();

    public TabbedEditor()
    {
        Text = "AIStudio Editor";
        Width = 1000;
        Height = 700;

        tabs.Dock = DockStyle.Fill;

        Controls.Add(tabs);
    }

    public void OpenFile(string path)
    {

        var page = new TabPage(Path.GetFileName(path));

        var editor = new TextBox();

        editor.Multiline = true;
        editor.ScrollBars = ScrollBars.Both;
        editor.Dock = DockStyle.Fill;

        editor.Text = File.ReadAllText(path);

        page.Controls.Add(editor);

        tabs.TabPages.Add(page);
    }
}

}