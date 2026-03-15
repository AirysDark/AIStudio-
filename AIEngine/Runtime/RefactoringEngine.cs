using AIStudio.Core.Runtime;
using System;
using System.Threading.Tasks;

namespace AIStudio.AIEngine
{
    public static class RefactoringEngine
    {
        public static async Task<string> Refactor(string code)
        {
            string prompt = "Refactor this code and improve readability:\n" + code;

            return await Task.Run(() =>
                ModelRuntime.Ask(prompt)
            );
        }
    }
}