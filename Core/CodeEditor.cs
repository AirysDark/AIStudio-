
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using ICSharpCode.AvalonEdit;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Core
{
    public class CodeEditor : UserControl
    {
        private ElementHost host;
        public TextEditor Editor;

        public CodeEditor()
        {
            host = new ElementHost();
            host.Dock = DockStyle.Fill;

            Editor = new TextEditor();
            Editor.ShowLineNumbers = true;

            host.Child = Editor;

            Controls.Add(host);
        }

        public string GetText()
        {
            return Editor.Text;
        }

        public void SetText(string text)
        {
            Editor.Text = text;
        }
    }
}
