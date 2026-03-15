
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;
using System.Threading.Tasks;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Workspace
{
    public class RoslynWorkspaceService
    {

        public MSBuildWorkspace Workspace;

        public async Task LoadSolution(string path)
        {

            Workspace = MSBuildWorkspace.Create();

            await Workspace.OpenSolutionAsync(path);

        }

    }
}
