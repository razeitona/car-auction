using CarAuctionPlatform.Domain.Models;
using CarAuctionPlatform.Domain.Repositories;
using CarAuctionPlatform.Domain.Repositories.Entities;

namespace CarAuctionPlatform.Infrastructure.Repositories
{
    internal class AuctionRepository : IAuctionRepository
    {
        // would use dapper for every CRUD operation
        public Task<AuctionEntity> GetAuctionAsync(string auctionId, string? region)
        {
            throw new NotImplementedException();
        }

        public Task<AuctionDetail> GetAuctionDetailAsync(string auctionId)
        {
            /*
             *  Sample of query to fetch auction detail information to join with other auction and bid table
             var query = @"SELECT * FROM Auctions INNER JOIN AuctionData ON Auctions.Id = AuctionData.AuctionId
                          INNER JOIN Bids
                          ON Auctions.Id = Bids.AuctionId
                          WHERE Auctions.Id = @auctionId";
            */
            throw new NotImplementedException();
        }
        public Task<AuctionEntity> CreateAuctionAsync(CreateAuctionRequest request)
        {
            // Would insert
            throw new NotImplementedException();
        }

        public Task<AuctionDetail> GetCrossAuctionDetailAsync(string auctionId, string regionId)
        {
            throw new NotImplementedException();
        }
    }
}
