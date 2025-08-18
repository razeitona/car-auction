using CarAuctionPlatform.Domain.Models;

namespace CarAuctionPlatform.Domain.Services.Regions;

public interface IRegionCoordinator
{

    event EventHandler<PartitionEventArgs> PartitionDetected;
    event EventHandler<PartitionEventArgs> PartitionHealed;

    Task<bool> IsRegionReachableAsync(string region);
    Task<T> ExecuteInRegionAsync<T>(string region, Func<Task<T>> operation);
    Task<PartitionStatus> GetPartitionStatusAsync();
}
