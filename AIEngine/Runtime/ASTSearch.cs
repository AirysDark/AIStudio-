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

public static class ASTSearch
{

    public static bool IsClass(SyntaxNode node)
    {

        return node is ClassDeclarationSyntax;

    }

}

}