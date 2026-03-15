
using System;
using System.IO;
using System.Collections.Generic;

namespace AIStudio.Core
{
    public class ProjectLoader
    {

        public List<string> Files = new List<string>();

        public void LoadProject(string path)
        {

            if(!File.Exists(path))
                return;

            var dir = Path.GetDirectoryName(path);

            foreach(var file in Directory.GetFiles(dir,"*.cs",SearchOption.AllDirectories))
            {
                Files.Add(file);
            }

        }

    }
}
