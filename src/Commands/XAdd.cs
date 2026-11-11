using CodeCrafters.Redis.Interfaces;
using CodeCrafters.Redis.Resp;
using CodeCrafters.Redis.Stream;

namespace CodeCrafters.Redis.Commands;

public class XAdd : ICommand
{
    private static readonly Dictionary<RespBulkString, RedisStream> Streams;
    
    static XAdd() { Streams = Program.Streams; }
    
    public static Task<byte[]> ExecuteAsync(RespArray input)
    {
        RespBulkString streamName = (RespBulkString)input.Items.ElementAt(1);
        StreamId sequence = StreamId.Parse((RespBulkString)input.Items.ElementAt(2));
        List<(RespBulkString key, RespBulkString value)> keyValueTuples = [];
        foreach (RespToken[] pair in input.Items.Skip(3).Chunk(2))
        {
            RespBulkString field = pair[0] as RespBulkString ?? throw new NullReferenceException();
            RespBulkString value = pair[1] as RespBulkString ?? throw new NullReferenceException();
            keyValueTuples.Add((field, value));
        }

        if (Streams.ContainsKey(streamName))
        {
            RedisStream stream = Streams[streamName];
            stream.Entries.Add(sequence, keyValueTuples);
        }
        else
        {
            RedisStream newStream = new();
            newStream.Entries.Add(sequence, keyValueTuples);
            Streams.Add(streamName, newStream);
        }

        return Task.FromResult(RespBulkString.FromString(sequence.JustGiveMeAFuckingString()).ToRespBytes());

    }
}