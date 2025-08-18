namespace CarAuctionPlatform.Domain.Models;

public class CreateAuctionRequest
{
    public CreateAuctionRequest(string regionId, int vehicleId, decimal initialBidAmount, DateTimeOffset startDate, DateTimeOffset endDate)
    {
        RegionId = regionId;
        VehicleId = vehicleId;
        InitialBidAmount = initialBidAmount;
        StartDate = startDate;
        EndDate = endDate;
    }

    public string RegionId { get; set; }
    public int VehicleId { get; set; }
    public decimal InitialBidAmount { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
}

