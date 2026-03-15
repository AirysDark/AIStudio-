using AIStudio.Core.Runtime;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AIStudio.Agents
{
    public class AISidebar : UserControl
    {
        TextBox chat = new TextBox();
        Button send = new Button();
        TextBox history = new TextBox();

        public AISidebar()
        {
            Width = 300;

            chat.Dock = DockStyle.Bottom;

            send.Text = "Ask AI";
            send.Dock = DockStyle.Bottom;

            history.Multiline = true;
            history.Dock = DockStyle.Fill;

            send.Click += async (s, e) =>
            {
                string reply = await Task.Run(() =>
                    ModelRuntime.Ask(chat.Text)
                );

                history.AppendText("User: " + chat.Text + Environment.NewLine);
                history.AppendText("AI: " + reply + Environment.NewLine + Environment.NewLine);

                chat.Clear();
            };

            Controls.Add(history);
            Controls.Add(send);
            Controls.Add(chat);
        }
    }
}