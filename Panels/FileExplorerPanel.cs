namespace AIStudio.Panels
{
using System;
using System.Windows.Forms;

public class FileExplorerPanel : Form
{

    public FileExplorerPanel()
    {

        Text = "Project Files";
        Width = 400;
        Height = 500;

        Label label = new Label();

        label.Text = "Project file explorer placeholder";
        label.Top = 20;
        label.Left = 20;

        Controls.Add(label);

    }

}
}