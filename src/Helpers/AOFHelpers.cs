using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Helpers;

public static class AOFHelpers
{

    private static string? _manifestFilePath = null;
    private static string? _aofFilePath = null;
    
    public static void AOFStartup(KeyValueDict config)
    {
        if (config["appendonly"].Equals("yes", StringComparison.OrdinalIgnoreCase))
        {
            // create the directory
            string appendOnlyPath = Path.Join(config["dir"], config["appenddirname"]);
            Directory.CreateDirectory(appendOnlyPath);
            
            // see if there is a manifest file already.
            _manifestFilePath = Path.Join(appendOnlyPath, $"{config["appendfilename"]}.manifest");
            if (File.Exists(_manifestFilePath))
            {
                // read the file
                string manifestFile = File.ReadAllText(_manifestFilePath);
                _aofFilePath = Path.Join(appendOnlyPath, manifestFile.Split(' ')[1]);
            }
            else
            {
                // create the append only file.
                _aofFilePath = Path.Join(appendOnlyPath, $"{config["appendfilename"]}.1.incr.aof");
                File.Create(_aofFilePath).Dispose();
                
                // create the manifest file
                string manifestContent = $"file {config["appendfilename"]}.1.incr.aof seq 1 type i";
                File.WriteAllText(_manifestFilePath, manifestContent);
            }
        }
        
    }

    public static byte[]? AOFGetBytes()
    {
        return _aofFilePath == null ? null : File.ReadAllBytes(_aofFilePath!);
    }

    public static void AOFWrite(byte[] token)
    {
        if (_manifestFilePath != null) File.AppendAllBytes(_aofFilePath!, token);
    }
    
}