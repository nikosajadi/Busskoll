// The settings from the command line, with their default values.
public record Options(int Vehicles = 10, int IntervalSeconds = 5)
{
    public const string Usage =
        "Usage: dotnet run --project simulator -- [--vehicles 1-500] [--interval 1-60 (seconds)]";

    // Returns null if something in the arguments is wrong.
    public static Options? Parse(string[] args)
    {
        var options = new Options();

        // Arguments come in pairs: a name and then its value.
        for (var i = 0; i < args.Length; i += 2)
        {
            if (i + 1 >= args.Length || !int.TryParse(args[i + 1], out var value))
                return null;

            switch (args[i])
            {
                case "--vehicles" when value is >= 1 and <= 500:
                    options = options with { Vehicles = value };
                    break;
                case "--interval" when value is >= 1 and <= 60:
                    options = options with { IntervalSeconds = value };
                    break;
                default:
                    return null;
            }
        }

        return options;
    }
}
