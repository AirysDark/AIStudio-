

using System.Windows.Forms;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Panels
{

public class BuildStatusPanel : UserControl
{

TextBox output;

public BuildStatusPanel()
{

Dock = DockStyle.Fill;

output = new TextBox();
output.Multiline = true;
output.Dock = DockStyle.Fill;

Controls.Add(output);

}

public void SetStatus(string text)
{

output.Text = text;

}

}

}

