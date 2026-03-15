
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Completion;
using System.Linq;
using System.Threading.Tasks;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Core
{
    public class IntelliSenseService
    {

        public async Task<string[]> GetSuggestions(Document document,int position)
        {

            var service = CompletionService.GetService(document);

            var results = await service.GetCompletionsAsync(document,position);

            if(results==null)
                return new string[0];

            return results.ItemsList.Select(x=>x.DisplayText).ToArray();

        }

    }
}
