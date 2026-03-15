
using Microsoft.Web.WebView2.WinForms;
using System.Windows.Forms;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.UI
{
public class MonacoEditor : WebView2
{

public MonacoEditor()
{

Dock = DockStyle.Fill;

CoreWebView2InitializationCompleted += (s,e)=>
{
NavigateToString(EditorHTML());
};

}

string EditorHTML()
{

return @"
<html>
<head>
<script src='https://cdnjs.cloudflare.com/ajax/libs/monaco-editor/0.44.0/min/vs/loader.min.js'></script>
</head>

<body style='margin:0'>
<div id='editor' style='width:100%;height:100%'></div>

<script>

require.config({ paths: { 'vs': 'https://cdnjs.cloudflare.com/ajax/libs/monaco-editor/0.44.0/min/vs' }});

require(['vs/editor/editor.main'], function () {

monaco.editor.create(document.getElementById('editor'), {

value: '// AIStudio Ready',
language: 'csharp',
theme: 'vs-dark'

});

});

</script>

</body>
</html>
";

}

}
}
