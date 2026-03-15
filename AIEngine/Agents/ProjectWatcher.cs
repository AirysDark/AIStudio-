
using System;
using System.IO;

namespace AIStudio.Agents
{
    public class ProjectWatcher
    {

        FileSystemWatcher watcher;

        public void Start(string path)
        {

            watcher = new FileSystemWatcher(path);

            watcher.IncludeSubdirectories = true;
            watcher.EnableRaisingEvents = true;

            watcher.Changed += OnChanged;
            watcher.Created += OnChanged;

        }

        void OnChanged(object sender,FileSystemEventArgs e)
        {

            Console.WriteLine("File updated: " + e.FullPath);

        }

    }
}
