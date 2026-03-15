
using AIStudio.AIEngine.Models;
using AIStudio.AIEngine.Planner.Tasks;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class TaskPlanner
    {

        ModelRouter router = new ModelRouter();

        public TaskPlan CreatePlan(string request,string code)
        {

            var plan = new TaskPlan();

            var prompt =
                "Analyze project code and produce tasks: " +
                request;

            var result = router.Run(prompt);

            // placeholder parsing
            plan.Add(
                new AITask(
                    "Example task from AI",
                    "ExampleFile.cs",
                    "Modify"
                )
            );

            return plan;

        }

    }
}
