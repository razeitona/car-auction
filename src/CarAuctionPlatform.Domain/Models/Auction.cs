using CarAuctionPlatform.Domain.Enums;

namespace CarAuctionPlatform.Domain.Models;

public class Auction
{

    public Auction(string id, string regionCode, int vehicleId, string auctionDescription, decimal initialBidAmount,
        DateTimeOffset startDate, DateTimeOffset endDate, AuctionStatus status, decimal currentBid)
    {
        Id = id;
        RegionCode = regionCode;
        VehicleId = vehicleId;
        AuctionDescription = auctionDescription;
        InitialBidAmount = initialBidAmount;
        StartDate = startDate;
        EndDate = endDate;
        Status = DateTimeOffset.UtcNow > endDate ? AuctionStatus.Ended : status;
        CreatedAt = DateTimeOffset.UtcNow;
        CurrentBid = currentBid;
    }

    public string Id { get; private set; }
    public string RegionCode { get; private set; }
    public int VehicleId { get; private set; }
    public string AuctionDescription { get; private set; }
    public decimal InitialBidAmount { get; private set; }
    public DateTimeOffset StartDate { get; private set; }
    public DateTimeOffset EndDate { get; private set; }
    public AuctionStatus Status { get; private set; }
    public decimal CurrentBid { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
}
