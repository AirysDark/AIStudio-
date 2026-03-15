
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class ModelRegistry
    {

        Dictionary<string,string> models =
            new Dictionary<string,string>();

        public void Register(string name,string path)
        {
            models[name] = path;
        }

        public string Get(string name)
        {

            if(models.ContainsKey(name))
                return models[name];

            return null;

        }

    }
}
