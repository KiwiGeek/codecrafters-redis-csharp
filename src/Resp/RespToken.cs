using System.Text.Json.Serialization;

namespace CodeCrafters.Redis.Resp;

[JsonDerivedType(typeof(RespBulkString))]
[JsonDerivedType(typeof(RespArray))]
[JsonDerivedType(typeof(RespSimpleString))]
public abstract class RespToken
{
    public abstract byte[] ToRespBytes();
    public abstract string ToJson();
}

public abstract class RespToken<T> : RespToken
{
    public abstract T Value { get; }
}

public interface IRespDecodable<TToken> where TToken : RespToken
{
    static abstract TToken Decode(ReadOnlySpan<byte> data, ref int offset);
}