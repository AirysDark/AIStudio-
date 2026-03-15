
using System.Windows.Forms;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Panels
{
    public class PatchPreview : UserControl
    {

        TextBox diff;

        public PatchPreview()
        {

            diff = new TextBox();
            diff.Multiline = true;
            diff.Dock = DockStyle.Fill;

            Controls.Add(diff);

        }

    }
}
