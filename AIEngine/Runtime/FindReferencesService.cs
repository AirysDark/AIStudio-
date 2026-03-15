using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FindSymbols;
using System.Collections.Generic;
using System.Threading.Tasks;

public static class FindReferencesService
{

    public static async Task<IEnumerable<ReferencedSymbol>> Find(
        Solution solution,
        ISymbol symbol
    )
    {

        return await SymbolFinder.FindReferencesAsync(symbol, solution);

    }

}

}