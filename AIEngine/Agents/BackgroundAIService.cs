using AIStudio.AIEngine.CodeAnalysis;
using AIStudio.Core.Runtime;
using System;
using System.Threading.Tasks;

namespace AIStudio.Agents
{
    public static class BackgroundAIService
    {
        public static async Task<string> AnalyzeProject(string root)
        {
            var files = WorkspaceIndexer.IndexWorkspace(root);

            string prompt = "Analyze this project structure: " +
                            string.Join(",", files);

            return await Task.Run(() =>
                ModelRuntime.Ask(prompt)
            );
        }
    }
}