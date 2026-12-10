using System.Buffers.Binary;
using System.Globalization;
using System.Text;
using CodeCrafters.Redis.Resp;

namespace CodeCrafters.Redis.Helpers;

internal static class RdbHelpers
{
    internal static void ReadRdb(string rdbFile, Dictionary<BulkString, (Token, DateTime)> variables, out ArbitraryMetadata arbitraryMetadata)
    {
        ArbitraryMetadata metadata = [];
        
        FileStream fs = File.OpenRead(rdbFile);
        using BinaryReader br = new (fs);
        ReadOnlySpan<byte> data = br.ReadBytes((int)fs.Length);
        fs.Close();
        //HexDump(data);
        
        // Header Section
        string redisMagicString = Encoding.ASCII.GetString(data[..5]);
        if (!redisMagicString.Equals("REDIS")) throw new Exception("Invalid REDIS Magic");
        int.TryParse(Encoding.ASCII.GetString(data[5..9]),out int redisVersionString);
        if (redisVersionString < 10) throw new Exception("Invalid REDIS version");

        int pointer = 9;
        bool done = false;
        while (pointer < data.Length && !done)
        {
            // determine the next section
            switch (data[pointer++])
            {
                case 0xFA:
                    ReadAuxiliaryField(data, metadata, ref pointer);
                    break;
                case 0xFB:
                    _ = ReadResizeDb(data, ref pointer);
                    break;
                case 0xFC:
                    // expiretimems
                    ReadKeyValuePairWithMillisecondExpiration(data, variables, ref pointer);
                    break;
                case 0xFD:
                    //expiretime
                    break;
                case 0xFE:
                    ReadSelectDb(data, ref pointer);
                    break;
                case 0xFF:
                    // EOF
                    done = true;
                    break;
                default:
                    // key-value pair without expiry
                    ReadKeyValuePair(data, variables, ref pointer);
                    break;
            }
        }
        
        arbitraryMetadata = metadata;
    }

    private static void ReadKeyValuePair(ReadOnlySpan<byte> data, Dictionary<BulkString, (Token, DateTime)> variables, ref int pointer)
    {
        string key = ReadString(data, ref pointer);
        string value = ReadString(data, ref pointer);
        variables.Add(BulkString.FromString(key), (BulkString.FromString(value), DateTime.MaxValue));
    }
    
    private static void ReadKeyValuePairWithMillisecondExpiration(ReadOnlySpan<byte> data, Dictionary<BulkString, (Token, DateTime)> variables, ref int pointer)
    {
        ulong expirationms = BinaryPrimitives.ReadUInt64LittleEndian(data[pointer..(pointer+8)]);
        pointer += 9;
        string key = ReadString(data, ref pointer);
        string value = ReadString(data, ref pointer);
        variables.Add(BulkString.FromString(key), (BulkString.FromString(value), UnixTimeStampToDateTime(expirationms)));
    }
    
    public static DateTime UnixTimeStampToDateTime(ulong unixTimeStamp)
    {
        DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        dateTime = dateTime.AddMilliseconds(unixTimeStamp).ToLocalTime();
        return dateTime;
    }
    
    private static (int databaseTableSize, int expiryTableSize) ReadResizeDb(ReadOnlySpan<byte> data, ref int pointer)
    {
        (ulong databaseSize, bool databaseEncoded) = ReadLength(data, ref pointer);
        (ulong expirySize, bool expiryEncoded) = ReadLength(data, ref pointer);
        if (databaseEncoded || expiryEncoded) throw new InvalidDataException("Invalid RESIZEDB size encoding");
        return (checked((int)databaseSize), checked((int)expirySize));
    }

    private static void ReadSelectDb(ReadOnlySpan<byte> _, ref int pointer)
    {
        pointer++;
        // ignored.
    }
    
    private static void ReadAuxiliaryField(ReadOnlySpan<byte> data, ArbitraryMetadata metadata, ref int pointer)
    {
        string key = ReadString(data, ref pointer);
        string value = ReadString(data, ref pointer);
        metadata.Add(key, value);
    }
    
    private static (ulong Length, bool Encoded) ReadLength(ReadOnlySpan<byte> data, ref int pointer)
    {
        byte prefix = data[pointer++];
        switch (prefix >> 6)
        {
            case 0b00: return ((ulong)(prefix & 0x3F), false);
            case 0b01: return ((ulong)(((prefix & 0x3F) << 8) | data[pointer++]), false);
            case 0b10:
                switch (prefix)
                {
                    case 0x80: uint length32 = BinaryPrimitives.ReadUInt32BigEndian(data[pointer..]);
                        pointer += 4;
                        return (length32, false);
                    case 0x81:
                        ulong length64 = BinaryPrimitives.ReadUInt64BigEndian(data[pointer..]);
                        pointer += 8;
                        return (length64, false);
                    default:
                        throw new InvalidDataException($"Unknown length prefix: {prefix:X2}");
                }
            case 0b11: return ((ulong)(prefix & 0x3F), true);
            default: throw new InvalidDataException();
        }
    }
    
    private static string ReadString(ReadOnlySpan<byte> data, ref int pointer)
    {
        (ulong length, bool encoded) = ReadLength(data, ref pointer);
        if (!encoded)
        {
            int count = checked((int)length);
            string value = Encoding.UTF8.GetString(data.Slice(pointer, count));
            pointer += count;
            return value;
        }

        switch (length)
        {
            case 0:
                sbyte value8 = unchecked((sbyte)data[pointer++]);
                return value8.ToString(CultureInfo.InvariantCulture);
            case 1:
                short value16 = BinaryPrimitives.ReadInt16LittleEndian(data[pointer..]);
                pointer += 2;
                return value16.ToString(CultureInfo.InvariantCulture);
            case 2:
                int value32 = BinaryPrimitives.ReadInt32LittleEndian(data[pointer..]);
                pointer += 4;
                return value32.ToString(CultureInfo.InvariantCulture);
            case 3:
                throw new NotSupportedException("LZF compression is not yet supported.");
            default:
                throw new InvalidDataException($"Unknown string encoding: {length}");
        }
    }

    /*private static void HexDump(ReadOnlySpan<byte> data, int bytesPerLine = 16)
    {
        for (int i = 0; i < data.Length; i += bytesPerLine)
        {
            Console.Write($"{i:X8}  ");

            // Hexadecimal
            for (int j = 0; j < bytesPerLine; j++)
            {
                if (i + j < data.Length)
                    Console.Write($"{data[i + j]:X2} ");
                else
                    Console.Write("   ");
            }

            Console.Write(" |");

            // ASCII
            for (int j = 0; j < bytesPerLine && i + j < data.Length; j++)
            {
                byte b = data[i + j];
                Console.Write(b is >= 32 and <= 126 ? (char)b : '.');
            }

            Console.WriteLine("|");
        }
    }*/
}