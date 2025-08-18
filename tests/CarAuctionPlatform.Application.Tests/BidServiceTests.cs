using CarAuctionPlatform.Application;
using CarAuctionPlatform.Application.Exceptions;
using CarAuctionPlatform.Application.Services.Bids;
using CarAuctionPlatform.Domain.Enums;
using CarAuctionPlatform.Domain.Models;
using CarAuctionPlatform.Domain.Repositories;
using CarAuctionPlatform.Domain.Repositories.Entities;
using CarAuctionPlatform.Domain.Services.Bids;
using CarAuctionPlatform.Domain.Services.Regions;
using Moq;

namespace CarAuctionPlatform.Tests;

public class BidServiceTests
{

    private readonly Mock<IRegionCoordinator> _regionCoordinatorMock;
    private readonly Mock<IRegionContext> _regionContextMock;
    private readonly Mock<IBidValidator> _bidValidatorMock;
    private readonly Mock<IBidRepository> _bidRepositoryMock;
    private readonly BidService _bidService;

    private readonly AuctionDetail _testAuction;

    public BidServiceTests()
    {
        _regionCoordinatorMock = new Mock<IRegionCoordinator>();
        _regionContextMock = new Mock<IRegionContext>();
        _bidValidatorMock = new Mock<IBidValidator>();
        _bidRepositoryMock = new Mock<IBidRepository>();

        _bidService = new BidService(
            _regionCoordinatorMock.Object,
            _regionContextMock.Object,
            _bidValidatorMock.Object,
            _bidRepositoryMock.Object);

        _testAuction = new AuctionDetail
        {
            RegionCode = "eu-west",
            Status = AuctionStatus.Active,
            VehicleId = Guid.NewGuid(),
            InitialBidAmount = 1000,
            CurrentBid = 1000,
            StartDate = DateTimeOffset.UtcNow.AddHours(-1),
            EndDate = DateTimeOffset.UtcNow.AddHours(1),
            Created = DateTimeOffset.UtcNow.AddHours(-1)
        };

    }


    [Fact]
    public async Task PlaceBid_WithNullRequest_ThrowsInvalidBidException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<InvalidBidException>(
            () => _bidService.PlaceBidAsync(_testAuction, null!));
    }

    [Fact]
    public async Task PlaceBid_WithInvalidBid_ReturnsFalseResult()
    {
        // Arrange
        var bidRequest = new BidRequest
        {
            UserId = Guid.NewGuid(),
            RegionId = "eu-west",
            BidAmount = 1500
        };
        _bidValidatorMock.Setup(x => x.ValidateBid(_testAuction, bidRequest))
            .Returns(new BidValidation(false, It.IsAny<string>()));

        // Act
        var result = await _bidService.PlaceBidAsync(_testAuction, bidRequest);

        // Assert
        Assert.False(result.Success);
    }

    [Fact]
    public async Task PlaceBid_LocalRegion_WithSucess()
    {
        // Arrange
        var bidRequest = new BidRequest
        {
            UserId = Guid.NewGuid(),
            RegionId = "eu-west",
            BidAmount = 1500
        };

        _regionContextMock.Setup(x => x.Region).Returns("eu-west");
        _bidValidatorMock.Setup(x => x.ValidateBid(_testAuction, bidRequest))
            .Returns(new BidValidation(true));
        _bidRepositoryMock.Setup(x => x.PlaceBidAsync(_testAuction.Id, It.IsAny<Bid>()))
            .ReturnsAsync(1);

        // Act
        var result = await _bidService.PlaceBidAsync(_testAuction, bidRequest);

        // Assert
        Assert.True(result.Success);
    }

    [Fact]
    public async Task PlaceBid_CrossRegion_WithSuccess()
    {
        // Arrange
        var bidRequest = new BidRequest
        {
            UserId = Guid.NewGuid(),
            RegionId = "eu-west",
            BidAmount = 1500
        };
        _testAuction.RegionCode = "us-west";

        _regionContextMock.Setup(x => x.Region).Returns("us-west");
        _bidValidatorMock.Setup(x => x.ValidateBid(_testAuction, bidRequest))
            .Returns(new BidValidation(true));
        _regionCoordinatorMock.Setup(x => x.IsRegionReachableAsync(bidRequest.RegionId))
            .ReturnsAsync(true);

        // Act
        var result = await _bidService.PlaceBidAsync(_testAuction, bidRequest);

        // Assert
        Assert.True(result.Success);
    }

    [Fact]
    public async Task PlaceBidAsync_UnreachableCrossRegion_StoreCrossRegionBid_WithSuccess()
    {
        // Arrange
        var bidRequest = new BidRequest
        {
            UserId = Guid.NewGuid(),
            RegionId = "eu-west",
            BidAmount = 1500
        };
        _testAuction.RegionCode = "us-west";

        _regionContextMock.Setup(x => x.Region).Returns("us-west");
        _bidValidatorMock.Setup(x => x.ValidateBid(_testAuction, bidRequest))
            .Returns(new BidValidation(true));
        _regionCoordinatorMock.Setup(x => x.IsRegionReachableAsync(bidRequest.RegionId))
            .ReturnsAsync(false);
        _bidRepositoryMock.Setup(x => x.PlaceBidCrossRegionAsync(_testAuction.Id, It.IsAny<Bid>()))
            .ReturnsAsync(1);

        // Act
        var result = await _bidService.PlaceBidAsync(_testAuction, bidRequest);

        // Assert
        Assert.True(result.Success);
        _bidRepositoryMock.Verify(x => x.PlaceBidCrossRegionAsync(_testAuction.Id, It.Is<Bid>(b =>
            b.Status == BidStatus.Pending)), Times.Once);
    }

}
