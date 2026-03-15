using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Rename;
using System.Threading.Tasks;

public static class RenameSymbolService
{

    public static async Task<Solution> Rename(
        Solution solution,
        ISymbol symbol,
        string newName
    )
    {

        return await Renamer.RenameSymbolAsync(
            solution,
            symbol,
            newName,
            solution.Options
        );

    }

}

}