
using System.Collections.Generic;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{
    public class SnapshotManager
    {

        List<WorkspaceSnapshot> history =
            new List<WorkspaceSnapshot>();

        public void Add(WorkspaceSnapshot snap)
        {

            history.Add(snap);

        }

        public WorkspaceSnapshot GetLatest()
        {

            if(history.Count==0)
                return null;

            return history[history.Count-1];

        }

    }
}
