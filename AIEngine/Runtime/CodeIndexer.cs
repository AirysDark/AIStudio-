
using System.IO;
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class CodeIndexer
    {

        public List<FileSummary> Files =
            new List<FileSummary>();

        public void Index(string path)
        {

            foreach(var file in Directory.GetFiles(path,"*.cs",SearchOption.AllDirectories))
            {

                Files.Add(
                    new FileSummary(
                        file,
                        "Summary placeholder"
                    )
                );

            }

        }

    }
}
