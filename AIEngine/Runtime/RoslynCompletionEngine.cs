using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
using Microsoft.CodeAnalysis.Text;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Completion;
using Microsoft.CodeAnalysis.Host.Mef;
using System.Linq;
using System.Threading.Tasks;

public static class RoslynCompletionEngine
{

    static AdhocWorkspace workspace =
        new AdhocWorkspace(MefHostServices.DefaultHost);

    public static async Task<string[]> GetCompletions(string code,int position)
    {

        var project = workspace.AddProject("CompletionProject",LanguageNames.CSharp);

        var document = workspace.AddDocument(project.Id,"code.cs",SourceText.From(code));

        var service = CompletionService.GetService(document);

        var results = await service.GetCompletionsAsync(document,position);

        if(results == null)
            return new string[0];

        return results.Items.Select(i => i.DisplayText).ToArray();

    }

}

}