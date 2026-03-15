using System;
using System.IO;

namespace AIStudio.AIEngine
{
    public class ClassDesigner
    {
        public void CreateClass(string folder, string name)
        {
            if (string.IsNullOrWhiteSpace(folder))
                throw new ArgumentException("Folder cannot be empty");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Class name cannot be empty");

            // Ensure folder exists
            Directory.CreateDirectory(folder);

            string code = @$"using System;

namespace AIStudio.AIEngine
{{
    public class {name}
    {{
    }}
}}";

            string file = Path.Combine(folder, name + ".cs");

            File.WriteAllText(file, code);
        }
    }
}