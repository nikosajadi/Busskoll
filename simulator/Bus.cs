// One made-up bus. It drives in small steps and slowly changes its speed and
// direction. It does not follow real roads.
public class Bus
{
    // Central Stockholm. Buses turn back when they get too far from here.
    private const double CenterLat = 59.3293;
    private const double CenterLng = 18.0686;
    private const double MaxKmFromCenter = 8;

    // One degree of latitude is about 111 km everywhere. A degree of longitude
    // gets shorter further north, and is about half of that in Stockholm.
    private const double KmPerDegreeLat = 111.32;
    private static readonly double KmPerDegreeLng =
        KmPerDegreeLat * Math.Cos(ToRadians(CenterLat));

    private double _lat;
    private double _lng;
    private double _speed;   // km/h
    private double _heading; // degrees, 0 = north, 90 = east

    public string Number { get; }

    public Bus(string number)
    {
        Number = number;

        // Start at a random place within about 5 km of the center.
        _lat = CenterLat + RandomBetween(-3.5, 3.5) / KmPerDegreeLat;
        _lng = CenterLng + RandomBetween(-3.5, 3.5) / KmPerDegreeLng;
        _speed = RandomBetween(20, 45);
        _heading = RandomBetween(0, 360);
    }

    // Drives for the given time.
    public void Move(TimeSpan time)
    {
        _speed = Math.Clamp(_speed + RandomBetween(-5, 5), 10, 50);
        _heading = Normalize(_heading + ChooseTurn());

        var km = _speed * time.TotalHours;
        _lat += km * Math.Cos(ToRadians(_heading)) / KmPerDegreeLat;
        _lng += km * Math.Sin(ToRadians(_heading)) / KmPerDegreeLng;
    }

    // The same fields as the server expects in POST /api/positions.
    public object ToPosition() => new
    {
        busNumber = Number,
        lat = Math.Round(_lat, 6),
        lng = Math.Round(_lng, 6),
        speed = Math.Round(_speed, 1),
        heading = Math.Round(_heading) % 360, // 359.7 rounds to 360, which means 0
        timestamp = DateTimeOffset.UtcNow
    };

    public override string ToString() =>
        $"Bus {Number}: {_lat:F5}, {_lng:F5}, {_speed:F0} km/h, heading {Math.Round(_heading) % 360}";

    // Normally a small random turn. Too far out: turn towards the center.
    private double ChooseTurn()
    {
        var kmNorth = (CenterLat - _lat) * KmPerDegreeLat;
        var kmEast = (CenterLng - _lng) * KmPerDegreeLng;

        if (Math.Sqrt(kmNorth * kmNorth + kmEast * kmEast) < MaxKmFromCenter)
            return RandomBetween(-15, 15);

        var headingToCenter = Math.Atan2(kmEast, kmNorth) * 180 / Math.PI;

        // The shortest way to turn, between -180 and 180 degrees.
        var difference = Normalize(headingToCenter - _heading + 180) - 180;
        return Math.Clamp(difference, -30, 30);
    }

    private static double Normalize(double degrees) => (degrees % 360 + 360) % 360;

    private static double ToRadians(double degrees) => degrees * Math.PI / 180;

    private static double RandomBetween(double min, double max) =>
        min + Random.Shared.NextDouble() * (max - min);
}
