namespace CodeCrafters.Redis.Resp;

public abstract class Token
{
    public abstract byte[] ToRespBytes();
    
    public static implicit operator byte[](Token token) => token.ToRespBytes();
    public static implicit operator Token(int value) => new Integer(Convert.ToInt64(value));
    public static implicit operator Token(long value) => new Integer(value);
}

// ReSharper disable once UnusedTypeParameter
public abstract class Token<T> : Token;

public interface IRespDecodable<out TToken> where TToken : Token
{
    static abstract TToken Decode(ReadOnlySpan<byte> data, ref int offset);
}

public sealed class NoResponse : Token
{
    public static NoResponse Instance { get; } = new();

    private NoResponse() { }

    public override byte[] ToRespBytes() => [];
}