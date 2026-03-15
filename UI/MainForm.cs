namespace AIStudio.UI
{

using System;
using System.Windows.Forms;

public class MainForm : Form
{

    Button chatButton = new Button();

    public MainForm()
    {
        Text = "AIStudio";

        Width = 800;
        Height = 500;

        chatButton.Text = "Open AI Chat";
        chatButton.Top = 20;
        chatButton.Left = 20;

        chatButton.Click += (s,e) =>
        {
            new ChatWindow().Show();
        };

        Controls.Add(chatButton);
    }
}

}