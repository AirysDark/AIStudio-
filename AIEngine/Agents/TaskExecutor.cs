
using AIStudio.AIEngine.Patch;
using AIStudio.AIEngine.Planner.Tasks;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class TaskExecutor
    {

        PatchEngine patch = new PatchEngine();

        public void Execute(AITask task,string newContent)
        {

            patch.ApplyPatch(task.TargetFile,newContent);

        }

    }
}
