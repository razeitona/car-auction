using CarAuctionPlatform.Domain.Enums;

namespace CarAuctionPlatform.Domain.Repositories.Entities;

public class AuctionDetail
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public required string RegionCode { get; set; }
    public required AuctionStatus Status { get; set; }
    public required Guid VehicleId { get; set; }
    public required decimal InitialBidAmount { get; set; }
    public required DateTimeOffset StartDate { get; set; }
    public required DateTimeOffset EndDate { get; set; }
    public required DateTimeOffset Created { get; set; }
    public required decimal CurrentBid { get; set; }


}
