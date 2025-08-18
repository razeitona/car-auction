using CarAuctionPlatform.Application.Exceptions;
using CarAuctionPlatform.Domain.Enums;
using CarAuctionPlatform.Domain.Models;
using CarAuctionPlatform.Domain.Repositories;
using CarAuctionPlatform.Domain.Repositories.Entities;
using CarAuctionPlatform.Domain.Services.Bids;
using CarAuctionPlatform.Domain.Services.Regions;

namespace CarAuctionPlatform.Application.Services.Bids
{
    public class BidService(IRegionCoordinator regionCoordinator, IRegionContext regionContext,
        IBidValidator bidValidator, IBidRepository bidRepo) : IBidService
    {
        public async Task<BidResult> PlaceBidAsync(AuctionDetail auction, BidRequest request)
        {
            if (request == null)
                throw new InvalidBidException();

            var bidDate = DateTimeOffset.UtcNow;

            var bidValidation = bidValidator.ValidateBid(auction, request);

            if (!bidValidation.IsValid)
            {
                return new BidResult(false, message: bidValidation.Message);
            }

            if (request.RegionId.Equals(regionContext.Region, StringComparison.InvariantCultureIgnoreCase))
            {
                return await PlaceBidLocalAsync(auction, request, bidDate);
            }
            else
            {
                if (await regionCoordinator.IsRegionReachableAsync(request.RegionId))
                {
                    return await PlaceBidInRegionAsync(auction, request, bidDate);
                }
                else
                {
                    return await PlaceBidCrossRegionAsync(auction, request, bidDate);
                }
            }
        }

        private async Task<BidResult> PlaceBidLocalAsync(AuctionDetail auction, BidRequest request, DateTimeOffset bidDate)
        {
            try
            {
                var bidEntity = new Bid
                {
                    AuctionId = auction.Id,
                    UserId = request.UserId,
                    Amount = request.BidAmount,
                    Status = BidStatus.Accepted,
                    RegisterDate = bidDate
                };

                var insertedBidId = await bidRepo.PlaceBidAsync(auction.Id, bidEntity);

                return new BidResult(true, insertedBidId, request.BidAmount, bidDate);
            }
            catch
            {
                // Log the exception 
                return new BidResult(false, message: "Bid wasn't placed");
            }
        }

        public async Task<BidResult> PlaceBidInRegionAsync(AuctionDetail auction, BidRequest request, DateTimeOffset bidDate)
        {
            try
            {
                // Request cross region
                return new BidResult(true, 1, request.BidAmount, bidDate);
            }
            catch
            {
                return await PlaceBidCrossRegionAsync(auction, request, bidDate);
            }
        }

        public async Task<BidResult> PlaceBidCrossRegionAsync(AuctionDetail auction, BidRequest request, DateTimeOffset bidDate)
        {
            try
            {
                var bidEntity = new Bid
                {
                    AuctionId = auction.Id,
                    UserId = request.UserId,
                    Amount = request.BidAmount,
                    Status = BidStatus.Pending,
                    RegisterDate = bidDate
                };

                var insertedBidId = await bidRepo.PlaceBidCrossRegionAsync(auction.Id, bidEntity);

                return new BidResult(true, insertedBidId, request.BidAmount, bidDate);
            }
            catch
            {
                // Log the exception
                return new BidResult(false, message: "Bid wasn't placed");
            }
        }

        public async Task<IEnumerable<Bid>> GetAuctionBidsAsync(string auctionId)
        {
            return await bidRepo.GetBidsFromAuctionAsync(auctionId);
        }
    }
}
