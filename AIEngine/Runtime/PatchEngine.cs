
using System.IO;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class PatchEngine
    {

        public void ApplyPatch(string file,string newContent)
        {

            if(!File.Exists(file))
                return;

            File.WriteAllText(file,newContent);

        }

    }
}
