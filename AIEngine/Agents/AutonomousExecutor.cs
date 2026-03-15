
using AIStudio.AIEngine.Planner;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class AutonomousExecutor
    {

        TaskExecutor executor = new TaskExecutor();

        public void Run(TaskPlan plan)
        {

            foreach(var task in plan.Tasks)
            {

                executor.Execute(task,"// AI modified content placeholder");

            }

        }

    }
}
