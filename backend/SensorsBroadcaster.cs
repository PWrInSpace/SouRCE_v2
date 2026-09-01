using Microsoft.AspNetCore.SignalR;

namespace backend;

public class SensorsBroadcaster(IHubContext<SensorsHub> hubContext)
{
    private readonly IHubContext<SensorsHub> _hubContext = hubContext;

    public async Task BroadcastSensorsData(object sensorsData)
    {
        await _hubContext.Clients.All.SendAsync("BroadcastSensorsData", sensorsData);
    }

}
