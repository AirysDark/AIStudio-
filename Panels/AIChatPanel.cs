
using System.Windows.Forms;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Panels
{
    public class AIChatPanel : UserControl
    {

        TextBox chatHistory;
        TextBox input;
        Button send;

        public AIChatPanel()
        {

            Dock = DockStyle.Fill;

            chatHistory = new TextBox();
            chatHistory.Multiline = true;
            chatHistory.Dock = DockStyle.Fill;
            chatHistory.ReadOnly = true;

            input = new TextBox();
            input.Dock = DockStyle.Bottom;

            send = new Button();
            send.Text = "Send";
            send.Dock = DockStyle.Bottom;

            Controls.Add(chatHistory);
            Controls.Add(send);
            Controls.Add(input);

        }

    }
}
