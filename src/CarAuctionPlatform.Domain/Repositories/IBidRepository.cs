using CarAuctionPlatform.Domain.Repositories.Entities;

namespace CarAuctionPlatform.Domain.Repositories;

public interface IBidRepository
{
    Task<long> PlaceBidAsync(string id, Bid bidEntity);
    Task<long> PlaceBidCrossRegionAsync(string id, Bid bidEntity);
    Task<IEnumerable<Bid>> GetBidsFromAuctionAsync(string auctionId);
}
