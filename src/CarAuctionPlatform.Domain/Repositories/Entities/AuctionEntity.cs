using CarAuctionPlatform.Domain.Enums;

namespace CarAuctionPlatform.Domain.Repositories.Entities;

public class AuctionEntity
{
    public string Id { get; set; }
    public required string RegionCode { get; set; }
    public required int VehicleId { get; set; }
    public required string AuctionDescription { get; set; }
    public required decimal InitialBidAmount { get; set; }
    public required DateTimeOffset StartDate { get; set; }
    public required DateTimeOffset EndDate { get; set; }
    public required AuctionStatus AuctionStatus { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
