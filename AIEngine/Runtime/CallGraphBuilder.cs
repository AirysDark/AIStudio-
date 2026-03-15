
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class CallGraphBuilder
    {

        public Dictionary<string,List<string>> Graph =
            new Dictionary<string,List<string>>();

        public void AddCall(string caller,string callee)
        {

            if(!Graph.ContainsKey(caller))
                Graph[caller] = new List<string>();

            Graph[caller].Add(callee);

        }

    }
}
