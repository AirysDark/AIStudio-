
using System.IO;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class RenameRefactor
    {

        public void RenameSymbol(string file,string oldName,string newName)
        {

            if(!File.Exists(file))
                return;

            var code = File.ReadAllText(file);

            code = code.Replace(oldName,newName);

            File.WriteAllText(file,code);

        }

    }
}
