
using System.IO;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{

public class ModuleGenerator
{

public void CreateModule(string root,string name)
{

string path = Path.Combine(root,name);

if(!Directory.Exists(path))
Directory.CreateDirectory(path);

}

}

}
