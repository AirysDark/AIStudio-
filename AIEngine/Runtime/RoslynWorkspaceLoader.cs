using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{

using Microsoft.CodeAnalysis.MSBuild;
using System.Threading.Tasks;

public static class RoslynWorkspaceLoader
{

    public static async Task LoadSolution(string solutionPath)
    {

        var workspace = MSBuildWorkspace.Create();

        await workspace.OpenSolutionAsync(solutionPath);

    }

}

}