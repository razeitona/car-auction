using CarAuctionPlatform.Domain.Models;
using CarAuctionPlatform.Domain.Repositories.Entities;

namespace CarAuctionPlatform.Domain.Repositories;

public interface IAuctionRepository
{
    Task<AuctionEntity> GetAuctionAsync(string auctionId, string? region);
    Task<AuctionDetail> GetAuctionDetailAsync(string auctionId);
    Task<AuctionEntity> CreateAuctionAsync(CreateAuctionRequest request);
    Task<AuctionDetail> GetCrossAuctionDetailAsync(string auctionId, string regionId);
}
