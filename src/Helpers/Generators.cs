using System.Security.Cryptography;
using System.Text;

namespace CodeCrafters.Redis.Helpers;

internal static class Generators
{
    internal static string Alphanumeric(int length)
    {
        if (length <= 0)
            throw new ArgumentException("Length must be greater than zero.");

        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        StringBuilder result = new StringBuilder(length);

        // Use cryptographically secure random number generator
        using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
        {
            byte[] buffer = new byte[4]; // 4 bytes for generating an int

            for (int i = 0; i < length; i++)
            {
                rng.GetBytes(buffer);
                // Convert bytes to a positive integer
                int randomValue = BitConverter.ToInt32(buffer, 0) & int.MaxValue;
                // Pick a character from the set
                result.Append(chars[randomValue % chars.Length]);
            }
        }

        return result.ToString();
    }
}