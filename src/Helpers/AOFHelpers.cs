using CodeCrafters.Redis.Classes;

namespace CodeCrafters.Redis.Helpers;

public static class AOFHelpers
{

    public static void AOFStartup(KeyValueDict config)
    {
        if (config["appendonly"].Equals("yes", StringComparison.OrdinalIgnoreCase))
        {
            // create the directory
            string appendOnlyPath = Path.Join(config["dir"], config["appenddirname"]);
            Directory.CreateDirectory(appendOnlyPath);
            
            // create the append only file.
            string appendOnlyFileName = $"{config["appendfilename"]}.1.incr.aof";
            File.Create(Path.Join(appendOnlyPath, appendOnlyFileName)).Dispose();
            
            // create the manifest file
            string manifestFileName = $"{config["appendfilename"]}.manifest";
            string manifestContent = $"file {appendOnlyFileName} seq 1 type i";
            File.WriteAllText(Path.Join(appendOnlyPath, manifestFileName), manifestContent);
        }
    }
    
}