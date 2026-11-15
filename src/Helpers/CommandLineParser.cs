using CodeCrafters.Redis.Classes;

namespace CodeCrafters.Redis.Helpers;

internal static class CommandLineParser
{
    internal static CommandLineSettings Parse(string[] args)
    {
        ushort port = 6379;
        string? replicateHost = null;
        ushort? replicatePort = null;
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
        
        return new CommandLineSettings(port, replicateHost, replicatePort);
    }
}