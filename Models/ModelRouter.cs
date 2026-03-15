using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Models
{

using System.Threading.Tasks;

public static class ModelRouter
{

    public static async Task<string> Route(string task,string content)
    {

        if(task == "autocomplete")
            return await ModelRuntime.Ask(content);

        if(task == "refactor")
            return await ModelRuntime.Ask(content);

        if(task == "analysis")
            return await ModelRuntime.Ask(content);

        return "";

    }

}

}