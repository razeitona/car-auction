using CarAuctionPlatform.Domain.Models;
using CarAuctionPlatform.Infrastructure.Services;
using System.Collections.Concurrent;

namespace CarAuctionPlatform.Tests;

public class RegionCoordinatorTests
{
    private readonly RegionCoordinator _regionCoordinator;
    private readonly ConcurrentDictionary<string, bool> _regionReachability = new();

    public RegionCoordinatorTests()
    {
        _regionCoordinator = new RegionCoordinator();

        _regionCoordinator.PartitionDetected += OnPartitionDetected;
        _regionCoordinator.PartitionHealed += OnPartitionHealed;
    }

    [Fact]
    public async Task ExecuteInRegion_WithSuccess()
    {
        // Arrange
        string region = "eu-west";
        // Act
        var regionStatus = await _regionCoordinator.ExecuteInRegionAsync(region, () => { return Task.FromResult(true); });
        // Assert
        Assert.True(regionStatus);
    }

    [Fact]
    public async Task ExecuteInRegion_Fails()
    {
        // Arrange
        string region = "eu-west";
        // Act && Assert
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await _regionCoordinator.ExecuteInRegionAsync<bool>(region, () => { throw new InvalidOperationException(); });
        });
    }

    [Fact]
    public async Task ExecuteInRegion_RegionNotReachable_Fails()
    {
        // Arrange
        string region = "us-west";

        // Act && Assert
        Assert.DoesNotContain(region, _regionReachability.Keys);
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await _regionCoordinator.ExecuteInRegionAsync(region, () => { return Task.FromResult(true); });
        });
        Assert.Contains(region, _regionReachability.Keys);
    }


    #region Region Reachability Events

    private void OnPartitionDetected(object? sender, PartitionEventArgs e)
    {
        _regionReachability.TryAdd(e.Region, false);
    }
    private void OnPartitionHealed(object? sender, PartitionEventArgs e)
    {
        _regionReachability.TryAdd(e.Region, true);
    }

    #endregion
}