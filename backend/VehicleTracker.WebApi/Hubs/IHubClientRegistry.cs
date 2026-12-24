namespace VehicleTracker.WebApi.Hubs;

public interface IHubClientRegistry
{
    void AddClient(string connectionId);

    void RemoveClient(string connectionId);
}
