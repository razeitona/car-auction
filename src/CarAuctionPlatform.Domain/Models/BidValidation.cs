namespace CarAuctionPlatform.Domain.Models;

public class BidValidation
{
    public BidValidation(bool isValid) : this(isValid, null) { }

    public BidValidation(bool isValid, string? message)
    {
        IsValid = isValid;
        Message = message;
    }

    public bool IsValid { get; set; }
    public string? Message { get; set; }
}
