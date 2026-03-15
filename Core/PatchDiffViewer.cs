
using System.Windows.Forms;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Core
{
    public class PatchDiffViewer : UserControl
    {

        SplitContainer split;

        TextBox original;
        TextBox modified;

        public PatchDiffViewer()
        {

            split = new SplitContainer();
            split.Dock = DockStyle.Fill;

            original = new TextBox();
            modified = new TextBox();

            original.Multiline = true;
            modified.Multiline = true;

            original.Dock = DockStyle.Fill;
            modified.Dock = DockStyle.Fill;

            split.Panel1.Controls.Add(original);
            split.Panel2.Controls.Add(modified);

            Controls.Add(split);

        }

        public void LoadDiff(string oldCode,string newCode)
        {

            original.Text = oldCode;
            modified.Text = newCode;

        }

    }
}
