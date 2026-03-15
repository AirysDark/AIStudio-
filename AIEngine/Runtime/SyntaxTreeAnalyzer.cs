using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis;
using System.IO;

public static class SyntaxTreeAnalyzer
{

    public static SyntaxTree ParseFile(string path)
    {

        var code = File.ReadAllText(path);

        return CSharpSyntaxTree.ParseText(code);

    }

}

}