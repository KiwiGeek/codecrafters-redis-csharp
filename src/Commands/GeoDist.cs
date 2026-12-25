using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Helpers;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class GeoDist : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        string set = (input.Items.ElementAt(1) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        string loc1Name = (input.Items.ElementAt(2) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        string loc2Name = (input.Items.ElementAt(3) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        
        double score1 = context.SortedSets[set][(loc1Name)];
        double score2 = context.SortedSets[set][(loc2Name)];
        
        (double latitude, double longitude) location1 = GeohashHelpers.Decode(Convert.ToInt64(score1));
        (double latitude, double longitude) location2 = GeohashHelpers.Decode(Convert.ToInt64(score2));
        
        double distance = GeohashHelpers.Haversine(location1.latitude, location1.longitude, location2.latitude, location2.longitude);
        return BulkString.FromString(distance.ToString());
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}