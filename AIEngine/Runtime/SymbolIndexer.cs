
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class SymbolIndexer
    {

        public List<string> Classes = new List<string>();
        public List<string> Functions = new List<string>();

        public void AddClass(string name)
        {
            Classes.Add(name);
        }

        public void AddFunction(string name)
        {
            Functions.Add(name);
        }

    }
}
