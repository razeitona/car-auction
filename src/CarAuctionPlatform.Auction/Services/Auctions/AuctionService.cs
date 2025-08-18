using CarAuctionPlatform.Application.Exceptions;
using CarAuctionPlatform.Domain.Enums;
using CarAuctionPlatform.Domain.Models;
using CarAuctionPlatform.Domain.Repositories;
using CarAuctionPlatform.Domain.Repositories.Entities;
using CarAuctionPlatform.Domain.Services.Auctions;
using CarAuctionPlatform.Domain.Services.Bids;
using CarAuctionPlatform.Domain.Services.Regions;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace CarAuctionPlatform.Application.Services.Auctions;

public class AuctionService : IAuctionService
{
    private readonly ILogger<AuctionService> _logger;
    private readonly IRegionContext _regionContext;
    private readonly IAuctionRepository _auctionRepo;
    private readonly IBidService _bidService;
    private readonly IRegionCoordinator _regionCoordinator;
    public AuctionService(ILogger<AuctionService> logger, IRegionContext regionContext,
    IAuctionRepository auctionRepo, IBidService bidService, IRegionCoordinator regionCoordinator)
    {
        _logger = logger;
        _regionContext = regionContext;
        _auctionRepo = auctionRepo;
        _bidService = bidService;
        _regionCoordinator = regionCoordinator;
    }

    private readonly ConcurrentDictionary<string, SemaphoreSlim> _auctionSemaphores = new();

    public async Task<Auction> CreateAuctionAsync(CreateAuctionRequest request)
    {
        if (request == null)
        {
            _logger.LogError("Invalid auction request: {CreateAuctionRequest}", request);
            throw new InvalidAuctionRequestException(request);
        }

        var auctionEntity = await _auctionRepo.CreateAuctionAsync(request);

        // Eventually push to a queue for other regions.

        // This is just simple would use Automapper or manual map with an IAuctionFactory injected
        return new Auction("auctionId", _regionContext.Region,
            auctionEntity.VehicleId,
            auctionEntity.AuctionDescription,
            auctionEntity.InitialBidAmount,
            auctionEntity.StartDate,
            auctionEntity.EndDate,
            auctionEntity.AuctionStatus,
            auctionEntity.InitialBidAmount);
    }

    public Task<Auction> GetAuctionAsync(string auctionId, ConsistencyLevel consistency)
    {
        throw new NotImplementedException("GetAuctionAsync with consistency level is not implemented yet.");
    }

    public async Task<BidResult> PlaceBidAsync(string auctionId, BidRequest request)
    {
        if (request == null)
        {
            throw new InvalidBidException("Bid request cannot be null.");
        }

        try
        {
            AuctionDetail? auctionDetail;

            if (request.RegionId.Equals(_regionContext.Region, StringComparison.InvariantCultureIgnoreCase))
            {
                auctionDetail = await GetAuctionDetailAsync(auctionId);
            }
            else
            {
                auctionDetail = await GetAuctionDetailInRegionAsync(auctionId, request.RegionId);
            }

            if (auctionDetail == null)
                throw new AuctionNotFoundException(auctionId);

            return await _bidService.PlaceBidAsync(auctionDetail, request);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error placing bid for auction {AuctionId}", auctionId);
            throw new InvalidBidException("An error occurred while placing the bid.", ex);
        }

    }

    public async Task<ReconciliationResult> ReconcileAuctionAsync(string auctionId)
    {
        var semaphore = _auctionSemaphores.GetOrAdd(auctionId, _ => new SemaphoreSlim(1, 1));

        await semaphore.WaitAsync();
        try
        {
            // Only one reconciliation per auction across all regions
            return await ProcessAuctionReconciliationAsync(auctionId);
        }
        finally
        {
            semaphore.Release();
        }
    }

    #region Auction Detail Methods

    private async Task<AuctionDetail?> GetAuctionDetailAsync(string auctionId)
    {
        try
        {
            return await _auctionRepo.GetAuctionDetailAsync(auctionId);
        }
        catch
        {
            _logger.LogError("Failed to fetch auction detail for auction {AuctionId}", auctionId);
            return default;
        }
    }

    private async Task<AuctionDetail?> GetAuctionDetailInRegionAsync(string auctionId, string regionId)
    {
        if (await _regionCoordinator.IsRegionReachableAsync(regionId))
        {
            return await GetAuctionDetailFromRegionAsync(auctionId, regionId);
        }
        else
        {
            return await GetCrossAuctionDetailAsync(auctionId, regionId);
        }
    }

    private async Task<AuctionDetail?> GetCrossAuctionDetailAsync(string auctionId, string regionId)
    {
        try
        {
            return await _auctionRepo.GetCrossAuctionDetailAsync(auctionId, regionId);
        }
        catch
        {
            _logger.LogError("Failed to fetch auction detail for auction {AuctionId} in region {RegionId} from local region data", auctionId, regionId);
            return default;
        }
    }

    private Task<AuctionDetail> GetAuctionDetailFromRegionAsync(string auctionId, string regionId)
    {
        // Request to other system environment
        throw new NotImplementedException("Fetching auction detail from a specific region is not implemented yet.");
    }


    #endregion

    #region Reconciciation Methods

    private Task<ReconciliationResult> ProcessAuctionReconciliationAsync(string auctionId)
    {
        // do work to reconcile the auction
        throw new NotImplementedException();
    }

    #endregion
}
