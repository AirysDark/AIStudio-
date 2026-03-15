using AIStudio.Core.Runtime;
using System;
using System.Threading.Tasks;

namespace AIStudio.Agents
{
    public static class AutoFixEngine
    {
        public static async Task<string> FixErrors(string errors)
        {
            string prompt = "Fix these compiler errors:\n" + errors;

            return await Task.Run(() =>
                ModelRuntime.Ask(prompt)
            );
        }
    }
}