

using System.Windows.Forms;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Panels
{

public class ModelStatusPanel : UserControl
{

Label status;

public ModelStatusPanel()
{

Dock = DockStyle.Fill;

status = new Label();
status.Dock = DockStyle.Fill;
status.Text = "Model Offline";

Controls.Add(status);

}

public void UpdateStatus(string text)
{

status.Text = text;

}

}

}

