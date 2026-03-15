
using System.Windows.Forms;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Models
{
    public class ModelSelector : ComboBox
    {

        public ModelSelector()
        {

            Dock = DockStyle.Top;

            Items.Add("Local Model");
            Items.Add("Online Model");

            SelectedIndex = 0;

        }

    }
}
