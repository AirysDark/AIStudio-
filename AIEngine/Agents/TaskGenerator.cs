
using AIStudio.AIEngine.Context;
using AIStudio.AIEngine.Planner;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class TaskGenerator
    {

        TaskPlanner planner = new TaskPlanner();
        CodeIndexer indexer = new CodeIndexer();

        public TaskPlan Generate(string projectPath)
        {

            indexer.Index(projectPath);

            var plan = planner.CreatePlan(
                "Improve and fix issues in project",
                "project code context"
            );

            return plan;

        }

    }
}
