
using System.Threading;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class AutonomousController
    {

        TaskGenerator generator = new TaskGenerator();
        AutonomousExecutor executor = new AutonomousExecutor();

        Thread? worker;

        public void Start(string projectPath)
        {

            worker = new Thread(()=>Run(projectPath));
            worker.IsBackground = true;
            worker.Start();

        }

        void Run(string path)
        {

            while(true)
            {

                var plan = generator.Generate(path);

                executor.Run(plan);

                Thread.Sleep(30000);

            }

        }

    }
}
