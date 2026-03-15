
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class VectorStore
    {

        Dictionary<string,List<float>> vectors =
            new Dictionary<string,List<float>>();

        public void Store(string key,List<float> vector)
        {
            vectors[key] = vector;
        }

        public List<float> Get(string key)
        {

            if(vectors.ContainsKey(key))
                return vectors[key];

            return null;

        }

    }
}
