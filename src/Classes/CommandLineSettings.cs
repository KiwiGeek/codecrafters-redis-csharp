namespace CodeCrafters.Redis.Classes;

public record CommandLineSettings(
    ushort Port = 6379, 
    string? ReplicaOfAddress = null, 
    ushort? ReplicaOfPort = null,
    string? Directory = null,
    string? DbFileName = null,
    string? AppendOnly = null,
    string? AppendDirectory = null,
    string? AppendFileName = null,
    string? AppendFSync = null);