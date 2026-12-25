using System.Globalization;
using CodeCrafters.Redis.Classes;
using CodeCrafters.Redis.Helpers;
using CodeCrafters.Redis.Resp;
using Array = CodeCrafters.Redis.Resp.Array;

namespace CodeCrafters.Redis.Commands;

internal abstract class GeoAdd : ICommand
{
    public static async Task<Token> ExecuteAsync(Array input, byte[] rawRequest, Context context)
    {
        //string set = (input.Items.ElementAt(1) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        //string name = (input.Items.ElementAt(4) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        string longitude =  (input.Items.ElementAt(2) as BulkString)?.ToString() ?? throw new InvalidOperationException();
        string latitude =  (input.Items.ElementAt(3) as BulkString)?.ToString() ?? throw new InvalidOperationException();

        if (!double.TryParse(longitude, CultureInfo.InvariantCulture, out double longitudeDouble)) throw new InvalidOperationException();
        if (!double.TryParse(latitude, CultureInfo.InvariantCulture, out double latitudeDouble)) throw new InvalidOperationException();

        if (longitudeDouble is < -180 or > 180) return new SimpleError("ERR invalid longitude");
        if (latitudeDouble is < -85.05112878 or > 85.05112878) return new SimpleError("ERR invalid latitude");
        
        // calculate the score
        long score = GeohashHelpers.Encode(latitudeDouble, longitudeDouble);
        
        // to store the results, we create ZAdd request and manually instantiate it.
        Array zAdd = [];
        zAdd.Items.Add(BulkString.FromString("ZAdd"));
        zAdd.Items.Add(input.Items.ElementAt(1));
        zAdd.Items.Add(BulkString.FromString(score.ToString(CultureInfo.InvariantCulture)));
        zAdd.Items.Add(input.Items.ElementAt(4));
        await ZAdd.ExecuteAsync(zAdd, [], context);

        return new Integer(1);
    }

    public static bool ExecuteDuringTransaction => false;
    public static bool ExecuteDuringSubscription => false;
}