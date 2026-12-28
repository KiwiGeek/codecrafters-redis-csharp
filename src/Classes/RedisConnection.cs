using System.Net.Sockets;
using CodeCrafters.Redis.Helpers;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Classes;

internal sealed class RedisConnection(Context context)
{
    private Socket Socket => context.Listener;

    internal async Task RunAsync()
    {
        try
        {
            using (Socket)
            {
                byte[]? aofBytes = AOFHelpers.AOFGetBytes();
                if (aofBytes != null)
                {
                    await ReplayAOFFileBytes(aofBytes);
                }
                await ReceiveCommandsAsync();
            }
        }
        catch (SocketException ex)
        {
            await Console.Error.WriteLineAsync($"Socket error: {ex}");
        }
        catch (Exception ex)
        {
            await Console.Error.WriteLineAsync($"Client error: {ex}");
        }
        finally
        {
            lock (context.Replicas)
            {
                context.Replicas.RemoveAll(r => r.Socket == Socket);
            }

            Console.WriteLine("Client disconnected.");
        }
    }

    private async Task ReplayAOFFileBytes(byte[] aofBytes)
    {
        int offset = 0;
        while (offset < aofBytes.Length)
        {
            int commandStart = offset;
            if (!RespDecoder.TryDecode(aofBytes, ref offset, out Token? token))
            {
                throw new InvalidDataException($"Invalid or incomplete AOF command at offset {commandStart}.");
            } 
            byte[] commandBytes = aofBytes[commandStart..offset];
            await ProcessCommandAsync(token, commandBytes, true);
        }
    }
    
    private async Task ReceiveCommandsAsync()
    {
        byte[] buffer = new byte[8192];
        int buffered = 0;

        while (true)
        {
            if (buffered == buffer.Length)
            {
                System.Array.Resize(ref buffer, buffer.Length * 2);
            }

            int length = await Socket.ReceiveAsync(buffer.AsMemory(buffered), SocketFlags.None);
            if (length == 0) break;
            buffered += length;
            int offset = 0;

            while (offset < buffered)
            {
                int commandStart = offset;

                if (!RespDecoder.TryDecode(buffer.AsSpan(0, buffered), ref offset, out Token? token))
                {
                    offset = commandStart;
                    break;
                }

                byte[] commandBytes = buffer[commandStart..offset];
                await ProcessCommandAsync(token, commandBytes);
            }

            if (offset > 0)
            {
                int remaining = buffered - offset;
                buffer.AsSpan(offset, remaining).CopyTo(buffer.AsSpan());
                buffered = remaining;
            }
        }
    }

    private async Task ProcessCommandAsync(Token? token, byte[] commandBytes, bool replaying = false)
    {
        try
        {
            Array input = token as Array ?? throw new InvalidOperationException();
            BulkString? command = input.Items[0] as BulkString;
            
            // anything but "auth" should fail when authentication is needed
            if (!context.Authenticated && context.Passwords.Any() && (bool)(!command?.ToString().ToLowerInvariant().Equals("auth"))!)
            {
                byte[] responseError = new SimpleError("NOAUTH you suck");
                await Socket.SendAllAsync(responseError);
                context.BytesProcessed += commandBytes.Length;
                return;
            }
            
            Token response = await ExecuteCommandAsync(input, commandBytes);
            if (!replaying)
            {
                byte[] responseBytes = response.ToRespBytes();

                if (responseBytes.Length > 0)
                {
                    await Socket.SendAllAsync(responseBytes.AsMemory());
                }
            }
            
            context.BytesProcessed += commandBytes.Length;
        }
        catch (Exception ex)
        {
            await Console.Error.WriteLineAsync($"Command error: {ex}");
            await Socket.SendAllAsync(new SimpleError("ERR internal server error"));
        }
    }

    private async Task<Token> ExecuteCommandAsync(Array input, byte[] commandBytes)
    {
        string commandName = (input.Items.First() as BulkString)?.ToString() ?? throw new InvalidOperationException();

        if (!context.Commands.TryGetValue(commandName, out CommandHandler? command))
        {
            return new SimpleError($"Command '{commandName}' not found");
        }

        if (context.Transactions != null && !command.ExecuteDuringTransaction)
        {
            context.Transactions.Add(input);
            return new SimpleString("QUEUED");
        }

        if (context.InSubscribeMode && !command.ExecuteDuringSubscription)
        {
            return new SimpleError($"ERR Can't execute '{commandName}' during Subscription");
        }

        return await command.ExecuteAsync(input, commandBytes, context);
    }
}