namespace AIStudio.AIEngine
{

using System;
using System.Collections.Generic;

public static class ErrorAnalyzer
{

    public static List<string> ExtractErrors(string buildOutput)
    {

        var errors = new List<string>();

        var lines = buildOutput.Split('\n');

        foreach(var l in lines)
        {

            if(l.ToLower().Contains("error"))
                errors.Add(l);

        }

        return errors;
    }
}

}