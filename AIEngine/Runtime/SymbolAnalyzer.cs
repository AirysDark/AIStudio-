using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

public static class SymbolAnalyzer
{

    public static string GetClassName(ClassDeclarationSyntax cls)
    {

        return cls.Identifier.Text;

    }

}

}