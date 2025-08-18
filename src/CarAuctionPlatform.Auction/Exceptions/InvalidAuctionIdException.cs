namespace CarAuctionPlatform.Application.Exceptions;

public class InvalidAuctionIdException(string auctionId) : Exception($"Invalid auction ID: {auctionId}")
{
}
