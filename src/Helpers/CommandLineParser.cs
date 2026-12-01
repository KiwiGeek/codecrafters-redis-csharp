using CodeCrafters.Redis.Classes;

namespace CodeCrafters.Redis.Helpers;

internal static class CommandLineParser
{
    internal static CommandLineSettings Parse(string[] args)
    {
        ushort port = 6379;
        string? replicateHost = null;
        ushort? replicatePort = null;
        string? directory = null;
        string? dbFileName = null;
        
        // find index of first --port or -p, if any
        int portIndex = Array.FindIndex(args, arg => arg == "--port" || arg == "-p");
        if (portIndex != -1) ushort.TryParse(args[portIndex + 1], out port);
        
        // find any replicas of
        int replicaOfIndex = Array.FindIndex(args, arg => arg == "--replicaof");
        if (replicaOfIndex != -1)
        {
            // the replicaof format is --replicaof "localhost 6379"
            replicateHost= args[replicaOfIndex + 1].Split(" ").First();
            replicatePort = ushort.Parse(args[replicaOfIndex + 1].Split(" ").ElementAt(1));
        }
        
        // find any dirs
        int dbIndex = Array.FindIndex(args, arg => arg == "--dir");
        if (dbIndex != -1) directory = args[dbIndex + 1];
        
        // find any dbFileName
        int dbFileNameIndex = Array.FindIndex(args, arg => arg == "--dbfilename");
        if (dbFileNameIndex != -1) dbFileName = args[dbFileNameIndex + 1];
        
        return new CommandLineSettings(port, replicateHost, replicatePort, directory, dbFileName);
    }
}