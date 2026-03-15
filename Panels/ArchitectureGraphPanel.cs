

using System.Windows.Forms;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Panels
{

public class ArchitectureGraphPanel : UserControl
{

TreeView graph;

public ArchitectureGraphPanel()
{

Dock = DockStyle.Fill;

graph = new TreeView();
graph.Dock = DockStyle.Fill;

Controls.Add(graph);

}

public void AddNode(string node)
{

graph.Nodes.Add(node);

}

}

}

