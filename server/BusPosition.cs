// A checked position of one bus. This is what the server stores and returns.
// Speed is in km/h. Heading is in degrees: 0 = north, 90 = east.
public record BusPosition(
    string BusNumber,
    double Lat,
    double Lng,
    double Speed,
    double Heading,
    DateTimeOffset Timestamp);
