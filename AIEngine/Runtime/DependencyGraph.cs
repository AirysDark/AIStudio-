
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class DependencyGraph
    {

        public Dictionary<string,List<string>> Graph =
            new Dictionary<string,List<string>>();

        public void AddDependency(string file,string dependsOn)
        {

            if(!Graph.ContainsKey(file))
                Graph[file]=new List<string>();

            Graph[file].Add(dependsOn);

        }

    }
}
