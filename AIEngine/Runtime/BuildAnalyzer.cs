
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class BuildAnalyzer
    {

        public string Analyze(List<string> errors)
        {

            if(errors.Count==0)
                return "Build successful";

            return "Errors detected: " + errors.Count;

        }

    }
}
