using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Core
{

using System.Collections.Generic;
using System.IO;

public static class DependencyGraph
{

    public static List<string> Scan(string path)
    {

        var files = new List<string>();

        foreach(var f in Directory.GetFiles(path,"*.cs",SearchOption.AllDirectories))
        {
            files.Add(f);
        }

        return files;
    }

}

}