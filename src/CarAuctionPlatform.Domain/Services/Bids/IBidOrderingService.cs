using CarAuctionPlatform.Domain.Models;
using CarAuctionPlatform.Domain.Repositories.Entities;

namespace CarAuctionPlatform.Domain.Services.Bids;

public interface IBidOrderingService
{
    Task<long> GetNextBidSequenceAsync(string auctionId);
    Task<BidAcceptance> ValidateBidOrderAsync(string auctionId, Bid bid);
    Task<IEnumerable<Bid>> GetOrderedBidsAsync(string auctionId, DateTime? since = null);
}
