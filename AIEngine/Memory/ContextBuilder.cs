
using System.Text;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class ContextBuilder
    {

        public string BuildContext(string code,string request)
        {

            StringBuilder ctx = new StringBuilder();

            ctx.AppendLine("Request:");
            ctx.AppendLine(request);

            ctx.AppendLine("Relevant Code:");
            ctx.AppendLine(code);

            return ctx.ToString();

        }

    }
}
