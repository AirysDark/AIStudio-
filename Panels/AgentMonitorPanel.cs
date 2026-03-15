

using System.Windows.Forms;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Panels
{

public class AgentMonitorPanel : UserControl
{

System.Windows.Forms.ListBox activity;

public AgentMonitorPanel()
{

Dock = DockStyle.Fill;

activity = new System.Windows.Forms.ListBox();
activity.Dock = DockStyle.Fill;

Controls.Add(activity);

}

public void Log(string message)
{

activity.Items.Add(message);

}

}

}

