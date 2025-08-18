using CarAuctionPlatform.Domain.Models;
using CarAuctionPlatform.Domain.Services.Regions;
using System.Globalization;

namespace CarAuctionPlatform.Application;

public class RegionContext : IRegionContext
{
    private string _region;
    private readonly IRegionCoordinator _regionCoordinator;
    public RegionContext(IRegionCoordinator regionCoordinator)
    {
        _region = CultureInfo.InvariantCulture.TwoLetterISOLanguageName;
        _regionCoordinator = regionCoordinator;

        _regionCoordinator.PartitionDetected += OnPartitionDetected;
        _regionCoordinator.PartitionHealed += OnPartitionHealed;
    }

    public string Region => _region;
    public void SetRegion(string region)
    {
        _region = region ?? throw new ArgumentNullException(nameof(region), "Region cannot be null.");
    }
    private void OnPartitionHealed(object? sender, PartitionEventArgs e)
    {
        throw new NotImplementedException();
    }

    private void OnPartitionDetected(object? sender, PartitionEventArgs e)
    {
        throw new NotImplementedException();
    }

}
