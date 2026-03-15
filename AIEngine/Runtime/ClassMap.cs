
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class ClassMap
    {

        public Dictionary<string,List<string>> Relationships =
            new Dictionary<string,List<string>>();

        public void AddRelation(string parent,string child)
        {

            if(!Relationships.ContainsKey(parent))
                Relationships[parent] = new List<string>();

            Relationships[parent].Add(child);

        }

    }
}
