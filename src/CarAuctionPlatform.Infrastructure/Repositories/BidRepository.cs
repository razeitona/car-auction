using CarAuctionPlatform.Domain.Repositories;
using CarAuctionPlatform.Domain.Repositories.Entities;

namespace CarAuctionPlatform.Infrastructure.Repositories
{
    public class BidRepository : IBidRepository
    {
        public Task<IEnumerable<Bid>> GetBidsFromAuctionAsync(string auctionId)
        {
            // WOULD do two queries, one for bids saved locally and valid
            // "SELECT * FROM Bid INNER JOIN Auction ON Bid.AuctionId = Auction.Id WHERE Auction.Id = @auctionId";
            // Then second query for pending approval bids depend on the requirement
            throw new NotImplementedException();
        }

        public Task<long> PlaceBidAsync(string id, Bid bidEntity)
        {
            // transactionally save the bid

            // Would implement a sempahore inside the repository as singleton repository to ensure that it's inserted one by one.
            // But only as a last case scenario if there are recurring concurrency problem. Otherwise would leave without.
            throw new NotImplementedException();
        }

        public Task<long> PlaceBidCrossRegionAsync(string id, Bid bidEntity)
        {
            // transactionally save the bid in the cross region bid table
            // Same conditions as above
            throw new NotImplementedException();
        }
    }
}
