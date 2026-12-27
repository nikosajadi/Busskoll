using System.Net.Http.Json;

const string ServerUrl = "http://localhost:5080";

var options = Options.Parse(args);
if (options is null)
{
    Console.Error.WriteLine(Options.Usage);
    return 1;
}

var interval = TimeSpan.FromSeconds(options.IntervalSeconds);
using var http = new HttpClient { BaseAddress = new Uri(ServerUrl), Timeout = TimeSpan.FromSeconds(5) };

// Ctrl+C stops all buses calmly instead of killing the program.
using var stop = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    stop.Cancel();
};

Console.WriteLine($"{options.Vehicles} buses, each sends every {options.IntervalSeconds} s to {ServerUrl}. Ctrl+C to stop.");

// All buses run at the same time. Their first sends are spread over one
// interval, so they don't all send at the same moment.
var buses = Enumerable.Range(0, options.Vehicles)
    .Select(i => RunBus(new Bus($"{101 + i}"), interval * i / options.Vehicles));

try
{
    await Task.WhenAll(buses);
}
catch (OperationCanceledException) when (stop.IsCancellationRequested)
{
    Console.WriteLine("Stopped.");
}

return 0;

// Sends the position of one bus again and again until the program stops.
async Task RunBus(Bus bus, TimeSpan startDelay)
{
    await Task.Delay(startDelay, stop.Token);
    using var timer = new PeriodicTimer(interval);

    do
    {
        await Send(bus);
        bus.Move(interval);
    }
    while (await timer.WaitForNextTickAsync(stop.Token));
}

// A failed send is only shown. The bus tries again at its next turn.
async Task Send(Bus bus)
{
    var time = DateTime.Now.ToString("HH:mm:ss.f");
    try
    {
        using var response = await http.PostAsJsonAsync("/api/positions", bus.ToPosition(), stop.Token);
        var result = response.IsSuccessStatusCode ? "" : $" - refused by the server ({(int)response.StatusCode})";
        Console.WriteLine($"{time}  {bus}{result}");
    }
    catch (Exception e) when (e is HttpRequestException or TaskCanceledException && !stop.IsCancellationRequested)
    {
        Console.WriteLine($"{time}  Bus {bus.Number}: can't reach the server, will try again");
    }
}
