using CarAuctionPlatform.Domain.Enums;

namespace CarAuctionPlatform.Domain.Repositories.Entities;

public class Bid
{
    public long Id { get; set; }
    public required string AuctionId { get; set; }
    public decimal Amount { get; set; }
    public Guid UserId { get; set; }
    public BidStatus Status { get; set; }
    public DateTimeOffset RegisterDate { get; set; }
    public DateTimeOffset Created { get; set; }
}
