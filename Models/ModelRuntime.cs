using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Models
{

using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

public static class ModelRuntime
{
    static HttpClient client = new HttpClient();

    public static string ModelEndpoint = "http://localhost:11434/api/generate";

    public static async Task<string> Ask(string prompt)
    {
        var json = "{\"prompt\": \"" + prompt + "\"}";

        var content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json"
        );

        var response = await client.PostAsync(ModelEndpoint, content);

        return await response.Content.ReadAsStringAsync();
    }
}

}