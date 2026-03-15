
using System.Net.Http;
using System.IO;
using System.Threading.Tasks;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{

public class ModelDownloader
{

public async Task DownloadModel(string url,string path)
{

using var client = new HttpClient();

var data = await client.GetByteArrayAsync(url);

File.WriteAllBytes(path,data);

}

}
}
