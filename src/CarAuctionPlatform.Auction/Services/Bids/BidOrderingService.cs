using CarAuctionPlatform.Domain.Models;
using CarAuctionPlatform.Domain.Repositories.Entities;
using CarAuctionPlatform.Domain.Services.Bids;

namespace CarAuctionPlatform.Application.Services.Bids
{
    public class BidOrderingService(IBidService bidService) : IBidOrderingService
    {
        public async Task<long> GetNextBidSequenceAsync(string auctionId)
        {
            var listOfBids = await bidService.GetAuctionBidsAsync(auctionId);

            return listOfBids.Any() ? listOfBids.Max(b => b.Id) + 1 : 1;
        }

        public Task<IEnumerable<Bid>> GetOrderedBidsAsync(string auctionId, DateTime? since = null)
        {
            throw new NotImplementedException();
        }

        public Task<BidAcceptance> ValidateBidOrderAsync(string auctionId, Bid bid)
        {
            throw new NotImplementedException();
        }
    }
}
