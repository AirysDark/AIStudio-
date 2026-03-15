
using System.Diagnostics;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Core
{
    public class LocalRuntimeManager
    {

        Process runtime;

        public void Start(string exePath,string modelPath)
        {

            runtime = new Process();

            runtime.StartInfo.FileName = exePath;
            runtime.StartInfo.Arguments =
                "--model " + modelPath +
                " --port 8080";

            runtime.StartInfo.CreateNoWindow = true;

            runtime.Start();

        }

        public void Stop()
        {

            if(runtime!=null && !runtime.HasExited)
                runtime.Kill();

        }

    }
}
