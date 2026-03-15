
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{

public class ProjectScaffolder
{

ArchitecturePlanner planner =
new ArchitecturePlanner();

ModuleGenerator modules =
new ModuleGenerator();

public void Build(string root,string goal)
{

var plan = planner.Plan(goal);

foreach(var m in plan)
{

modules.CreateModule(root,m);

}

}

}

}
