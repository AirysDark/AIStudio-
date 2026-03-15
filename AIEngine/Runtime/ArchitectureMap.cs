
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class ArchitectureMap
    {

        Dictionary<string,List<string>> modules =
            new Dictionary<string,List<string>>();

        public void AddModule(string name)
        {

            modules[name] = new List<string>();

        }

        public void AddDependency(string module,string dependency)
        {

            if(modules.ContainsKey(module))
                modules[module].Add(dependency);

        }

    }
}
