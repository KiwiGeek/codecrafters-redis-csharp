namespace CodeCrafters.Redis.Resp;

public abstract class RespToken
{
    public abstract byte[] ToRespBytes();
    public abstract string JustGiveMeAFuckingString();
}

public abstract class RespToken<T> : RespToken;

public interface IRespDecodable<out TToken> where TToken : RespToken
{
    static abstract TToken Decode(ReadOnlySpan<byte> data, ref int offset);
}