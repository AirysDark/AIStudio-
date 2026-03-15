using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Core
{

using System.Diagnostics;

public static class BuildSystem
{

    public static string Build()
    {

        var p = new Process();

        p.StartInfo.FileName = "dotnet";
        p.StartInfo.Arguments = "build";

        p.StartInfo.RedirectStandardOutput = true;
        p.StartInfo.UseShellExecute = false;

        p.Start();

        return p.StandardOutput.ReadToEnd();

    }
}

}