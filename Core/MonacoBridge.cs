

using Microsoft.Web.WebView2.WinForms;
using System.Threading.Tasks;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Core
{

public class MonacoBridge
{

WebView2 web;

public MonacoBridge(WebView2 w)
{

web = w;

}

public async Task<string> GetCode()
{

var result =
await web.ExecuteScriptAsync(
"AIStudio.getCode();"
);

return result;

}

public async Task InsertCode(string code)
{

string script =
"AIStudio.insertCode(`" + code + "`);";

await web.ExecuteScriptAsync(script);

}

public async Task ShowGhost(string text)
{

string script =
"AIStudio.showGhost(`" + text + "`);";

await web.ExecuteScriptAsync(script);

}

public async Task MarkError(int line,string message)
{

string script =
"AIStudio.markError(" + line + ",'" + message + "');";

await web.ExecuteScriptAsync(script);

}

}

}

