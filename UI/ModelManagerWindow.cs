namespace AIStudio.UI
{
using System;
using System.Windows.Forms;

public class ModelManagerWindow : Form
{

    public ModelManagerWindow()
    {

        Text = "Model Manager";
        Width = 500;
        Height = 300;

        Label label = new Label();

        label.Text = "Model manager interface placeholder";
        label.Top = 20;
        label.Left = 20;

        Controls.Add(label);

    }

}
}