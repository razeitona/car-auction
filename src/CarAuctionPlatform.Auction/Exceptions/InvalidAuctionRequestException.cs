using CarAuctionPlatform.Domain.Models;
using System.Text.Json;

namespace CarAuctionPlatform.Application.Exceptions;

public class InvalidAuctionRequestException(CreateAuctionRequest? request) : Exception(JsonSerializer.Serialize(request))
{
}
