
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class MultiFileRefactor
    {

        RenameRefactor rename = new RenameRefactor();

        public void Apply(List<string> files,string oldName,string newName)
        {

            foreach(var file in files)
            {

                rename.RenameSymbol(file,oldName,newName);

            }

        }

    }
}
