namespace CarAuctionPlatform.Application;

public interface IRegionContext
{
    string Region { get; }
    void SetRegion(string region);
}
