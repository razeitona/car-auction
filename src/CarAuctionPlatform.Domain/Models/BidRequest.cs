namespace CarAuctionPlatform.Domain.Models;

public class BidRequest
{
    public Guid UserId { get; set; }
    public required string RegionId { get; set; }
    public decimal BidAmount { get; set; }
}
