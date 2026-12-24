using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Common.Interfaces;

public interface ISystemMetricsService
{
    void RecordSuccessfulPoll();

    void RecordFailedPoll();

    void RecordRecordsWritten(int count);

    void IncrementConnectedClients();

    void DecrementConnectedClients();

    SystemStatusDto GetStatus();
}
