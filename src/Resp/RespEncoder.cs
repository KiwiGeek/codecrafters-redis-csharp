namespace CodeCrafters.Redis.Resp;

public static class RespEncoder
{
    public static byte[] Encode(RespToken token) => token.ToRespBytes();
}