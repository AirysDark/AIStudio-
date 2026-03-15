namespace AIStudio.Models
{
using System;
using System.IO;

public static class ModelManager
{

    public static void ListModels()
    {

        string path = "../config/models.json";

        if(File.Exists(path))
        {
            Console.WriteLine("Model registry detected.");;
        }
        else
        {
            Console.WriteLine("No model registry found.");;
        }

    }

}
}