namespace CarAuctionPlatform.Domain.Models
{
    public class BidResult
    {
        public BidResult(bool success, long? bidId = null, decimal? bidAmount = null, DateTimeOffset? bidDate = null, string? message = null)
        {
            Success = success;
            BidId = bidId;
            BidAmount = bidAmount;
            BidDate = bidDate;
            Message = message;
        }

        public bool Success { get; set; }
        public long? BidId { get; set; }
        public decimal? BidAmount { get; set; }
        public DateTimeOffset? BidDate { get; set; }
        public string? Message { get; set; }
    }
}
