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

public static class SymbolGraph
{
    public static Dictionary<string,List<string>> BuildGraph(string root)
    {
        var graph = new Dictionary<string,List<string>>();

        foreach(var file in Directory.GetFiles(root,"*.cs",SearchOption.AllDirectories))
        {
            graph[file] = new List<string>();
        }

        return graph;
    }
}

}