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
using Microsoft.CodeAnalysis.CSharp.Syntax;

public static class RoslynRefactorEngine
{

    public static SyntaxNode RenameMethod(MethodDeclarationSyntax method,string newName)
    {

        return method.WithIdentifier(
            SyntaxFactory.Identifier(newName)
        );

    }

}

}