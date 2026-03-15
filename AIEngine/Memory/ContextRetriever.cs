
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class ContextRetriever
    {

        SemanticSearchEngine search =
            new SemanticSearchEngine();

        public List<string> Retrieve(string prompt)
        {

            return search.Search(prompt);

        }

    }
}
