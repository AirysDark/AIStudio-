

using System.Windows.Forms;
using AIStudio.UI.Panels;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.UI
{

public class DevDashboard : Form
{

SplitContainer split;

AgentMonitorPanel agents;
TaskQueuePanel tasks;
BuildStatusPanel build;
ModelStatusPanel model;
ArchitectureGraphPanel arch;

public DevDashboard()
{

Text = "AIStudio Dev Dashboard";
Width = 1200;
Height = 800;

split = new SplitContainer();
split.Dock = DockStyle.Fill;

agents = new AgentMonitorPanel();
tasks = new TaskQueuePanel();
build = new BuildStatusPanel();
model = new ModelStatusPanel();
arch = new ArchitectureGraphPanel();

TabControl tabs = new TabControl();
tabs.Dock = DockStyle.Fill;


var tab_Agents = new TabPage("Agents");
tab_Agents.Controls.Add(agents);
tabs.TabPages.Add(tab_Agents);


var tab_Tasks = new TabPage("Tasks");
tab_Tasks.Controls.Add(tasks);
tabs.TabPages.Add(tab_Tasks);


var tab_Build = new TabPage("Build");
tab_Build.Controls.Add(build);
tabs.TabPages.Add(tab_Build);


var tab_Model = new TabPage("Model");
tab_Model.Controls.Add(model);
tabs.TabPages.Add(tab_Model);


var tab_Architecture = new TabPage("Architecture");
tab_Architecture.Controls.Add(arch);
tabs.TabPages.Add(tab_Architecture);


split.Panel1.Controls.Add(tabs);

Controls.Add(split);

}

}

}

