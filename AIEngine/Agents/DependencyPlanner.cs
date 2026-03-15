
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{

public class DependencyPlanner
{

Dictionary<string,List<string>> deps =
new Dictionary<string,List<string>>();

public void Add(string module,string dependency)
{

if(!deps.ContainsKey(module))
deps[module] = new List<string>();

deps[module].Add(dependency);

}

}

}
