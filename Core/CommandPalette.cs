namespace AIStudio.Core
{

using System;
using System.Windows.Forms;

public class CommandPalette : Form
{

    TextBox input = new TextBox();
    System.Windows.Forms.ListBox results = new System.Windows.Forms.ListBox();

    public CommandPalette()
    {

        Text = "Command Palette";

        Width = 400;
        Height = 300;

        input.Dock = DockStyle.Top;
        results.Dock = DockStyle.Fill;

        results.Items.Add("Refactor File");
        results.Items.Add("Explain Code");
        results.Items.Add("Fix Build Errors");

        Controls.Add(results);
        Controls.Add(input);

    }

}

}