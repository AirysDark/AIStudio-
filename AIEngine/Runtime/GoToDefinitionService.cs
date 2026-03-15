using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.FindSymbols;
using System.Linq;
using System.Threading.Tasks;

public static class GoToDefinitionService
{

    public static async Task<ISymbol> FindDefinition(Document document, int position)
    {

        var root = await document.GetSyntaxRootAsync();

        var token = root.FindToken(position);

        var model = await document.GetSemanticModelAsync();

        var symbol = model.GetSymbolInfo(token.Parent).Symbol;

        return symbol;

    }

}

}