// The JSON body of POST /api/positions, before it is checked.
// Every field can be null, so a missing field gives a clear error
// instead of silently becoming 0.
public record PositionRequest(
    string? BusNumber,
    double? Lat,
    double? Lng,
    double? Speed,
    double? Heading,
    DateTimeOffset? Timestamp)
{
    private const int MaxBusNumberLength = 20;
    private const double MaxSpeed = 200;

    // Allows small clock differences. Without a limit, one wrong clock could
    // send a date far ahead and block all later positions for that bus.
    private static readonly TimeSpan MaxClockDifference = TimeSpan.FromMinutes(1);

    // Returns one message per wrong field. An empty result means all is fine.
    public Dictionary<string, string[]> Validate(DateTimeOffset now)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(BusNumber) || BusNumber.Trim().Length > MaxBusNumberLength)
            errors["busNumber"] = [$"Required, at most {MaxBusNumberLength} characters."];

        if (Lat is null or < -90 or > 90)
            errors["lat"] = ["Required, between -90 and 90."];

        if (Lng is null or < -180 or > 180)
            errors["lng"] = ["Required, between -180 and 180."];

        if (Speed is null or < 0 or > MaxSpeed)
            errors["speed"] = [$"Required, between 0 and {MaxSpeed} km/h."];

        if (Heading is null or < 0 or >= 360)
            errors["heading"] = ["Required, from 0 up to (not including) 360."];

        if (Timestamp is null)
            errors["timestamp"] = ["Required, for example 2026-01-31T12:00:00Z."];
        else if (Timestamp > now + MaxClockDifference)
            errors["timestamp"] = ["Must not be in the future."];

        return errors;
    }

    // Call this only when Validate found no errors.
    public BusPosition ToPosition() => new(
        BusNumber!.Trim(),
        Lat!.Value,
        Lng!.Value,
        Speed!.Value,
        Heading!.Value,
        Timestamp!.Value.ToUniversalTime());
}
