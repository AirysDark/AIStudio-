using System.IO;

using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{

    public class TestGenerator
    {

        public void Generate(string className, string path)
        {

            string code = @"
using System;

using System;

using System;

using System;

using System;

using System;

namespace AIStudio.AIEngine
{

public class " + className + @"Tests
{

public void Test1()
{

// TODO: implement test

}

}

}
";

            File.WriteAllText(path, code);

        }

    }

}