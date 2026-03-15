
using System.Diagnostics;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class BuildRunner
    {

        public string Run(string projectPath)
        {

            Process build = new Process();

            build.StartInfo.FileName = "dotnet";
            build.StartInfo.Arguments = "build " + projectPath;

            build.StartInfo.RedirectStandardOutput = true;
            build.StartInfo.UseShellExecute = false;

            build.Start();

            string output = build.StandardOutput.ReadToEnd();

            build.WaitForExit();

            return output;

        }

    }
}
