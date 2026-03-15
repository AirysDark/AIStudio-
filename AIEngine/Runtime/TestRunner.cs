
using System.Diagnostics;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class TestRunner
    {

        public string Run(string project)
        {

            Process test = new Process();

            test.StartInfo.FileName = "dotnet";
            test.StartInfo.Arguments = "test " + project;

            test.StartInfo.RedirectStandardOutput = true;
            test.StartInfo.UseShellExecute = false;

            test.Start();

            string output = test.StandardOutput.ReadToEnd();

            test.WaitForExit();

            return output;

        }

    }
}
