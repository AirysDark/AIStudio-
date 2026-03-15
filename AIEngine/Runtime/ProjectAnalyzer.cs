
using System.IO;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class ProjectAnalyzer
    {

        public string ReadFile(string path)
        {

            if(!File.Exists(path))
                return "";

            return File.ReadAllText(path);

        }

    }
}
