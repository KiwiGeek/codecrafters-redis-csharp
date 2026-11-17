namespace CodeCrafters.Redis.Resp;

public sealed class RawResponse(byte[] bytes) : Token
{
    public override byte[] ToRespBytes() => bytes;
}