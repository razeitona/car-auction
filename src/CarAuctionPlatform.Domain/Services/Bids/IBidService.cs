using CarAuctionPlatform.Domain.Models;
using CarAuctionPlatform.Domain.Repositories.Entities;

namespace CarAuctionPlatform.Domain.Services.Bids;

public interface IBidService
{
    Task<IEnumerable<Bid>> GetAuctionBidsAsync(string auctionId);
    Task<BidResult> PlaceBidAsync(AuctionDetail auction, BidRequest request);
}
