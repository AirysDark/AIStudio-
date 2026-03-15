
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class LlamaServerConnector
    {

        HttpClient client = new HttpClient();

        public async Task<string> Prompt(string prompt)
        {

            var content = new StringContent(
                prompt,
                Encoding.UTF8,
                "text/plain"
            );

            var response = await client.PostAsync(
                "http://localhost:8080/completion",
                content
            );

            return await response.Content.ReadAsStringAsync();

        }

    }
}
