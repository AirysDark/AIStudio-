
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class ErrorParser
    {

        public List<string> Parse(string buildOutput)
        {

            var errors = new List<string>();

            var lines = buildOutput.Split('\n');

            foreach(var line in lines)
            {

                if(line.Contains("error"))
                    errors.Add(line);

            }

            return errors;

        }

    }
}
