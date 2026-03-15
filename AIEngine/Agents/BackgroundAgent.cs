
using System.Threading;
using AIStudio.AIEngine.Graph;
using AIStudio.AIEngine.Memory;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.Agents
{
    public class BackgroundAgent
    {

        DependencyGraph graph = new DependencyGraph();
        VectorMemory memory = new VectorMemory();

        Thread? worker;

        public void Start()
        {

            worker = new Thread(Run);
            worker.IsBackground = true;
            worker.Start();

        }

        void Run()
        {

            while(true)
            {

                ScanProject();

                Thread.Sleep(10000);

            }

        }

        void ScanProject()
        {

            // placeholder for scanning logic

        }

    }
}
