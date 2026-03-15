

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

public class AIClient
{

HttpClient client = new HttpClient();

public async Task<string> Prompt(string text)
{

var response = await client.PostAsync(
"http://localhost:8080/completion",
new StringContent(text,Encoding.UTF8,"text/plain")
);

return await response.Content.ReadAsStringAsync();

}

}

}

