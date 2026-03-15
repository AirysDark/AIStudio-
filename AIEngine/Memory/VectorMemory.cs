
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class VectorMemory
    {

        Dictionary<string,float[]> embeddings = new Dictionary<string,float[]>();

        public void Store(string key,float[] vector)
        {
            embeddings[key]=vector;
        }

        public float[] Get(string key)
        {
            if(embeddings.ContainsKey(key))
                return embeddings[key];

            return null;
        }

    }
}
