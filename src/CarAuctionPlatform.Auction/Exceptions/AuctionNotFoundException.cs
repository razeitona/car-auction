namespace CarAuctionPlatform.Application.Exceptions;

public class AuctionNotFoundException(string auctionId) : Exception($"Auction not found: {auctionId}")
{
}
