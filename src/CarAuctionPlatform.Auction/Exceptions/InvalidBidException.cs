namespace CarAuctionPlatform.Application.Exceptions;

public class InvalidBidException(string? message = null, Exception? exception = null) : Exception(message, exception)
{
}
