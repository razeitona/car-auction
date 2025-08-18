using CarAuctionPlatform.Domain.Models;
using CarAuctionPlatform.Domain.Repositories.Entities;

namespace CarAuctionPlatform.Domain.Services.Bids;

public interface IBidValidator
{
    BidValidation ValidateBid(AuctionDetail auction, BidRequest request);
}
