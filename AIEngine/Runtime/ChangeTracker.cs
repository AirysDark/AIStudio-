
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class ChangeTracker
    {

        public List<string> Changes =
            new List<string>();

        public void Record(string change)
        {

            Changes.Add(change);

        }

    }
}
