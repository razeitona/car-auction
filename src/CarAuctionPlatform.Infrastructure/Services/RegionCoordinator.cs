using CarAuctionPlatform.Domain.Models;
using CarAuctionPlatform.Domain.Services.Regions;
using Microsoft.Extensions.Hosting;
using System.Collections.Concurrent;

namespace CarAuctionPlatform.Infrastructure.Services;

public class RegionCoordinator : IRegionCoordinator, IHostedService
{
    private readonly ConcurrentDictionary<string, bool> _regionReachability = new();
    public event EventHandler<PartitionEventArgs>? PartitionDetected;
    public event EventHandler<PartitionEventArgs>? PartitionHealed;

    public async Task<T> ExecuteInRegionAsync<T>(string region, Func<Task<T>> operation)
    {
        var isReachable = await IsRegionReachableAsync(region);

        if (!isReachable)
        {
            OnPartitionDetected(new PartitionEventArgs(region, false));
            throw new InvalidOperationException($"Region '{region}' is not reachable.");
        }

        try
        {
            // Would consider to implement a retry policy here
            var result = await operation();
            OnPartitionHealed(new PartitionEventArgs(region, true));
            return result;
        }
        catch
        {
            // Log the exception if needed
            OnPartitionDetected(new PartitionEventArgs(region, false));
            throw;
        }
    }

    public Task<PartitionStatus> GetPartitionStatusAsync()
    {
        // Would think to had a region specific partition status.
        throw new NotImplementedException();
    }

    public Task<bool> IsRegionReachableAsync(string region)
    {
        try
        {
            //Ping specific region to check connectivity
            // Would consider to implement a retry policy here
            if (region.Equals("us-west", StringComparison.InvariantCultureIgnoreCase))
                throw new InvalidOperationException("Simulated unreachable region for demo purposes.");

            SetRegionReachStatus(region, true);
            return Task.FromResult(true);
        }
        catch
        {
            // Log the exception if needed
            SetRegionReachStatus(region, false);
            return Task.FromResult(false);
        }
    }

    private void SetRegionReachStatus(string region, bool status)
    {
        if (_regionReachability.ContainsKey(region))
        {
            _regionReachability[region] = status;
        }
    }

    protected virtual void OnPartitionDetected(PartitionEventArgs e) => PartitionDetected?.Invoke(this, e);

    protected virtual void OnPartitionHealed(PartitionEventArgs e) => PartitionHealed?.Invoke(this, e);

    public Task StartAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
