
using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Agents
{
    public class AgentCoordinator
    {

        PlannerAgent planner = new PlannerAgent();
        CoderAgent coder = new CoderAgent();
        TesterAgent tester = new TesterAgent();
        ReviewerAgent reviewer = new ReviewerAgent();

        public string Execute(string goal)
        {

            var plan = planner.CreatePlan(goal);

            var code = coder.GenerateCode(plan);

            var test = tester.CreateTest(goal);

            if(reviewer.Approve(code))
                return "Agent workflow completed";

            return "Review failed";

        }

    }
}
