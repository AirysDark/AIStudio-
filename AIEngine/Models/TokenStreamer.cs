
using System.Net.Http;
using System.Threading.Tasks;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class TokenStreamer
    {

        HttpClient client = new HttpClient();

        public async Task<string> Stream(string prompt)
        {

            var response = await client.PostAsync(
                "http://localhost:8080/completion",
                new StringContent(prompt)
            );

            return await response.Content.ReadAsStringAsync();

        }

    }
}
