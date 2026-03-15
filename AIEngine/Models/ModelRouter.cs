
using System;

namespace AIStudio.AIEngine
{
    public class ModelRouter
    {

        public string CurrentModel="local";

        public string Run(string prompt)
        {

            if(CurrentModel=="local")
                return RunLocal(prompt);

            return RunOnline(prompt);

        }

        string RunLocal(string prompt)
        {
            return "[LOCAL MODEL OUTPUT]\n"+prompt;
        }

        string RunOnline(string prompt)
        {
            return "[ONLINE MODEL OUTPUT]\n"+prompt;
        }

    }
}
