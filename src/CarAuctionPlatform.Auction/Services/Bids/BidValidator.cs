using CarAuctionPlatform.Domain.Models;
using CarAuctionPlatform.Domain.Repositories.Entities;
using CarAuctionPlatform.Domain.Services.Bids;

namespace CarAuctionPlatform.Application.Services.Bids;

internal class BidValidator : IBidValidator
{
    public BidValidation ValidateBid(AuctionDetail auction, BidRequest request)
    {
        // This could use fluent validation instead to create a rule with specific error messages for those.
        if (auction == null)
        {
            return new BidValidation(false, "Auction not found.");
        }

        // Might add a second extra validation to ensure the end date is respected.
        // Depend on the logic how the auction end result is done.
        if (auction.EndDate < DateTimeOffset.UtcNow)
        {
            return new BidValidation(false, "Auction has already ended.");
        }

        if (request.BidAmount <= 0)
        {
            return new BidValidation(false, "Bid amount must be greater than zero.");
        }

        if (request.BidAmount <= auction.CurrentBid)
        {
            return new BidValidation(false, "Bid is lower then current bid amount.");
        }

        return new BidValidation(true);
    }
}
