using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Workspace
{

using System.Collections.Generic;
using System.IO;

public static class WorkspaceIndexer
{
    public static List<string> IndexWorkspace(string root)
    {
        var files = new List<string>();

        foreach(var file in Directory.GetFiles(root,"*.cs",SearchOption.AllDirectories))
        {
            files.Add(file);
        }

        return files;
    }
}

}