using CarAuctionPlatform.Application;
using CarAuctionPlatform.Application.Services.Auctions;
using CarAuctionPlatform.Domain.Enums;
using CarAuctionPlatform.Domain.Models;
using CarAuctionPlatform.Domain.Repositories;
using CarAuctionPlatform.Domain.Repositories.Entities;
using CarAuctionPlatform.Domain.Services.Bids;
using CarAuctionPlatform.Domain.Services.Regions;
using Microsoft.Extensions.Logging;
using Moq;

namespace CarAuctionPlatform.Tests;

public class AuctionServiceTests
{
    private readonly AuctionService _auctionService;
    private readonly Mock<ILogger<AuctionService>> _loggerMock = new();
    private readonly Mock<IAuctionRepository> _auctionRepoMock = new();
    private readonly Mock<IRegionContext> _auctionRegionContext = new();
    private readonly Mock<IRegionCoordinator> _regionCoordinator = new();
    private readonly Mock<IBidService> _bidService = new();

    public AuctionServiceTests()
    {
        _auctionService = new AuctionService(_loggerMock.Object, _auctionRegionContext.Object, _auctionRepoMock.Object, _bidService.Object, _regionCoordinator.Object);
    }

    [Fact]
    public async Task CreateAuctionAsync_WithSuccess()
    {
        // Arrange
        var vehicleId = 1;
        var initialBidAmount = 100;
        var createAuctionRequest = new CreateAuctionRequest("eu-west", vehicleId, initialBidAmount, DateTime.UtcNow, DateTime.UtcNow.AddHours(1));

        _auctionRepoMock.Setup(x => x.CreateAuctionAsync(createAuctionRequest))
            .ReturnsAsync(new AuctionEntity
            {
                Id = "123",
                RegionCode = "eu-west",
                AuctionDescription = "new auction",
                InitialBidAmount = initialBidAmount,
                StartDate = createAuctionRequest.StartDate,
                EndDate = createAuctionRequest.EndDate,
                VehicleId = vehicleId,
                AuctionStatus = AuctionStatus.Created,
                CreatedAt = DateTimeOffset.UtcNow
            });

        // Act
        var auction = await _auctionService.CreateAuctionAsync(createAuctionRequest);

        // Assert
        _auctionRepoMock.Verify(repo => repo.CreateAuctionAsync(createAuctionRequest), Times.Once);
        Assert.NotNull(auction);
    }
}