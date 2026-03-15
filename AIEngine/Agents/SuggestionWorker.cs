using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Agents
{

using System.Threading.Tasks;

public static class SuggestionWorker
{

    public static async Task<string> Request(string code)
    {

        return await InlineSuggestionEngine.GetSuggestion(code);

    }

}

}