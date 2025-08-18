namespace CarAuctionPlatform.Domain.Models;

public class BidAcceptance
{
    public bool IsValid { get; set; }
    public long BidOrder { get; set; }
}
