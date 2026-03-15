using AIStudio.Core.Runtime;
using System;
using System.Threading.Tasks;

namespace AIStudio.Agents
{
    public static class CodeAgent
    {
        public static async Task<string> ImproveCode(string code)
        {
            string prompt = "Improve this code:\n" + code;

            return await Task.Run(() =>
                ModelRuntime.Ask(prompt)
            );
        }
    }
}