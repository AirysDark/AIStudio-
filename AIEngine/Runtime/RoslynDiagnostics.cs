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
using System.Collections.Generic;

public static class RoslynDiagnostics
{

    public static List<Diagnostic> Analyze(string code)
    {

        var tree = CSharpSyntaxTree.ParseText(code);

        var compilation = CSharpCompilation.Create(
            "Analysis",
            new[] { tree },
            new[] {
                MetadataReference.CreateFromFile(typeof(object).Assembly.Location)
            }
        );

        var diagnostics = compilation.GetDiagnostics();

        return new List<Diagnostic>(diagnostics);

    }

}

}