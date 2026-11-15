using CodeCrafters.Redis.Classes;

namespace CodeCrafters.Redis.Helpers;

internal static class CommandLineParser
{
    internal static CommandLineSettings Parse(string[] args)
    {
        ushort port = 6379;
        // find index of first --port or -p, if any
        int portIndex = Array.FindIndex(args, arg => arg == "--port" || arg == "-p");
        if (portIndex != -1) ushort.TryParse(args[portIndex + 1], out port);
        
        return new CommandLineSettings(port);
    }
}