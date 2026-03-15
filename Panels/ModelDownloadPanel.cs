
using System.Windows.Forms;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Panels
{
    public class ModelDownloadPanel : UserControl
    {

        TextBox url;
        Button download;

        public ModelDownloadPanel()
        {

            url = new TextBox();
            url.Dock = DockStyle.Top;

            download = new Button();
            download.Text = "Download Model";
            download.Dock = DockStyle.Top;

            Controls.Add(download);
            Controls.Add(url);

        }

    }
}
