using CarAuctionPlatform.Domain.Enums;

namespace CarAuctionPlatform.Domain.Models
{
    public class ReconciliationResult
    {
        public ReconciliationStatus Status { get; set; } = ReconciliationStatus.InProgress;
        public Dictionary<string, object> Errors { get; set; } = [];
    }
}
