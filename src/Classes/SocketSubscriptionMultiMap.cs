using System.Net.Sockets;

namespace CodeCrafters.Redis.Classes;

public class SocketSubscriptionMultiMap
{
    private readonly Dictionary<Socket, HashSet<string>> _forward = new();
    private readonly Dictionary<string, HashSet<Socket>> _reverse = new();

    public void Add(Socket socket, string value)
    {
        if (!_forward.TryGetValue(socket, out HashSet<string>? values)) _forward[socket] = values = [];
        if (!_reverse.TryGetValue(value, out HashSet<Socket>? sockets)) _reverse[value] = sockets = [];
        values.Add(value);
        sockets.Add(socket);
    }

    public void Remove(Socket socket, string value)
    {
        if (_forward.TryGetValue(socket, out HashSet<string>? values))
        {
            values.Remove(value);
            if (values.Count == 0) _forward.Remove(socket);
        }

        if (_reverse.TryGetValue(value, out HashSet<Socket>? sockets))
        {
            sockets.Remove(socket);
            if (sockets.Count == 0) _reverse.Remove(value);
        }
    }

    public void Remove(Socket socket)
    {
        if (!_forward.Remove(socket, out HashSet<string>? values)) return;
        foreach (string value in values)
        {
            HashSet<Socket> sockets = _reverse[value];
            sockets.Remove(socket);
            if (sockets.Count == 0) _reverse.Remove(value);
        }
    }

    public IEnumerable<string> GetValues(Socket socket)
    {
        if (!_forward.TryGetValue(socket, out HashSet<string>? values)) yield break;
        foreach (string value in values) yield return value;
    }

    public IEnumerable<Socket> GetSockets(string value)
    {
        if (!_reverse.TryGetValue(value, out HashSet<Socket>? sockets)) yield break;
        foreach (Socket socket in sockets) yield return socket;
    }

    public bool Contains(Socket socket, string value)
    {
        return _forward.TryGetValue(socket, out HashSet<string>? values) && values.Contains(value);
    }
}