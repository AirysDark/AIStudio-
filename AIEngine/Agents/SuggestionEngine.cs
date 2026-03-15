using AIStudio.Core.Runtime;
using System;
using System.Threading.Tasks;

namespace AIStudio.Agents
{
    public static class SuggestionEngine
    {
        public static async Task<string> Suggest(string code)
        {
            string prompt = "Suggest improvements for this code:\n" + code;

            return await Task.Run(() =>
                ModelRuntime.Ask(prompt)
            );
        }
    }
}