using AIStudio.Core.BuildSystem;
using System;
using System.Threading.Tasks;

namespace AIStudio.Agents
{
    public static class AICommandDispatcher
    {
        public static async Task<string> Execute(string command)
        {
            if (command == "Fix Build Errors")
            {
                string output = BuildSystem.Build();
                return await AutoFixEngine.FixErrors(output);
            }

            return "Command not implemented.";
        }
    }
}