

using Microsoft.Web.WebView2.WinForms;
using System.Windows.Forms;
using System.IO;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Core
{

public class MonacoEditor : UserControl
{

WebView2 web;

public MonacoEditor()
{

Dock = DockStyle.Fill;

web = new WebView2();
web.Dock = DockStyle.Fill;

Controls.Add(web);

Load += MonacoEditor_Load;

}

async void MonacoEditor_Load(object sender,System.EventArgs e)
{

await web.EnsureCoreWebView2Async();

string path =
Path.Combine(
Application.StartupPath,
"Editor/web/editor.html"
);

web.Source = new System.Uri(path);

}

}

}

