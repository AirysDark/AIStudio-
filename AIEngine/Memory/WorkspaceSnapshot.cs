
using System;
using System.Collections.Generic;

namespace AIStudio.AIEngine
{
    public class WorkspaceSnapshot
    {

        public DateTime Timestamp;

        public Dictionary<string,string> Files =
            new Dictionary<string,string>();

        public WorkspaceSnapshot()
        {

            Timestamp = DateTime.Now;

        }

    }
}
