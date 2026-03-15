using AIStudio.Core.Runtime;
using System;
using System.Threading.Tasks;

namespace AIStudio.Agents
{
    public static class InlineSuggestionEngine
    {
        public static async Task<string> GetSuggestion(string context)
        {
            string prompt = "Continue this code:\n" + context;

            return await Task.Run(() =>
                ModelRuntime.Ask(prompt)
            );
        }
    }
}