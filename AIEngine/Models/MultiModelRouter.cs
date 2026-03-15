
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class MultiModelRouter
    {

        Dictionary<string,string> models =
            new Dictionary<string,string>();

        public void Register(string name,string endpoint)
        {
            models[name] = endpoint;
        }

        public string GetEndpoint(string name)
        {

            if(models.ContainsKey(name))
                return models[name];

            return null;

        }

    }
}
