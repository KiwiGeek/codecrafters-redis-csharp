using System.Globalization;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Helpers;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class GeoSearch : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        string set = (input.Items.ElementAt(1) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        string searchMode = (input.Items.ElementAt(2) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        double lng = Convert.ToDouble((input.Items.ElementAt(3) as BulkString)?.ToString() ?? throw new InvalidOperationException(), CultureInfo.InvariantCulture) ;
        double lat =  Convert.ToDouble((input.Items.ElementAt(4) as BulkString)?.ToString() ?? throw new InvalidOperationException(), CultureInfo.InvariantCulture) ;
        string byRadius = (input.Items.ElementAt(5) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        double meters = double.Parse((input.Items.ElementAt(6) as BulkString)?.ToString() ?? throw new InvalidOperationException());
        
        // we brute force this. We get each location from the set, calculate its distance, and if it's within the distance, add it to the 
        // result set.
        Array results = [];

        foreach (KeyValuePair<string, double> location in context.SortedSets[set])
        {
            // get the lat/long of that location
            (double latitude, double longitude) loc = GeohashHelpers.Decode(Convert.ToInt64(location.Value));
            
            // print the distance
            double distance = GeohashHelpers.Haversine(lat, lng, loc.latitude, loc.longitude);
            if (distance < meters)
            {
                results.Items.Add(BulkString.FromString(location.Key));
            }
        }
        
        return results;
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}