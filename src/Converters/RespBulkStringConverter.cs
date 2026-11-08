using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Converters;

public class RespBulkStringConverter: JsonConverter<RespBulkString>
{
    public override RespBulkString? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        throw new NotImplementedException();
    }

    public override void Write(Utf8JsonWriter writer, RespBulkString value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(Encoding.UTF8.GetString(value.Value));
    }
}