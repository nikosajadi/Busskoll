using System.Collections.Concurrent;

// Keeps the latest position of each bus in memory.
// Everything is gone when the server stops.
public class PositionStore
{
    // Many buses can send at the same time, so this must be thread-safe.
    private readonly ConcurrentDictionary<string, BusPosition> _latest = new();

    // Saves the position only if it is newer than the one we have.
    // Returns true if it was saved.
    public bool Update(BusPosition position)
    {
        var kept = _latest.AddOrUpdate(
            position.BusNumber,
            position,
            (_, current) => position.Timestamp > current.Timestamp ? position : current);

        return ReferenceEquals(kept, position);
    }

    public IEnumerable<BusPosition> GetAll() =>
        _latest.Values.OrderBy(p => p.BusNumber, StringComparer.Ordinal);
}
