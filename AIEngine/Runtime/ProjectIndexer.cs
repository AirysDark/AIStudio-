using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{

using System.Collections.Generic;
using System.IO;

public static class ProjectIndexer
{

    public static List<string> Index(string root)
    {

        var files = new List<string>();

        foreach(var f in Directory.GetFiles(root,"*.cs",SearchOption.AllDirectories))
        {
            files.Add(f);
        }

        return files;

    }
}

}