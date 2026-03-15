

using System.Diagnostics;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{

public class LocalLLMServer
{

Process server;

public void Start(string exe,string model)
{

server = new Process();

server.StartInfo.FileName = exe;
server.StartInfo.Arguments =
"--model " + model + " --port 8080";

server.StartInfo.CreateNoWindow = true;

server.Start();

}

public void Stop()
{

if(server!=null && !server.HasExited)
server.Kill();

}

}

}

