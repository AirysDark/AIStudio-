

using System.Windows.Forms;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Panels
{

public class TaskQueuePanel : UserControl
{

System.Windows.Forms.ListBox tasks;

public TaskQueuePanel()
{

Dock = DockStyle.Fill;

tasks = new System.Windows.Forms.ListBox();
tasks.Dock = DockStyle.Fill;

Controls.Add(tasks);

}

public void AddTask(string task)
{

tasks.Items.Add(task);

}

}

}

