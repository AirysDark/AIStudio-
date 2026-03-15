using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Core
{

using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

public static class RuntimeManager
{

    static HttpClient client = new HttpClient();

    public static async Task<string> AskAI(string prompt)
    {

        var json = "{\"prompt\": \"" + prompt + "\"}";

        var content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json"
        );

        var response = await client.PostAsync(
            "http://localhost:11434/api/generate",
            content
        );

        return await response.Content.ReadAsStringAsync();
    }
}

}