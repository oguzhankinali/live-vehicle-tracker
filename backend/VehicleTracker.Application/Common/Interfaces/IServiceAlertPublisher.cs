namespace VehicleTracker.Application.Common.Interfaces;

public interface IServiceAlertPublisher
{
    /// <summary>Tells connected clients to reload the alerts.</summary>
    void PublishAlertsChanged();
}
