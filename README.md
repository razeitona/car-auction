# Car Auction - Distributed System

**Previews note**: _For better visualization of mermaid charts would recommend https://stackedit.io/
Or install mermaid plugin in VS Code or VS_


## Context

This document describes a proposal architecture for a distributed car auction platform.

Not all code was implemented in the project, but believe that what was implemented is useful to understand the desired approach.

By understanding of requirements, the cross-region connection will be direct request. So, would not focus every implementation on event or message queue system cross-regions.
Even that for most, if not all the cases, the event or message queue system would be the best approach to ensure consistency and reliability of the system.

### 1. Database

Each region would have their own database where it's region data will be stored.
But, other region's data would also be stored in the same database, such as `Auction` metadata, to provide quick response time.
Local region database would store `Bids` that were placed to cross-region auctions but on a different table from the bids that were placed in the same region, so that when the partition is healed we could validate them.

The draft schema file `CarAuctionSchema.sql` can be found in the *CarAuctionPlatform.Infrastructure* project under the *SqlScripts* folder.

## Auction Management

Auction management being the core of the system we will **prioritize consistency**.
We need to ensure that the auction is correctly created in the region where the auction is being created.

Eventually, afterwards, we can send an event to other regions to notify them about the new auction.
The message would contain auction metadata necessary for other regions to store and display without any validation.

```mermaid
graph LR
    A[Client] -->|Auction Created|D[(Region Database)]
    A --> SB[Service Bus]
    SB --> RP[Region Processor]
    RP --> RD[Region Database]
```

When cross region auctions are requested we would prioritize request to the specific region system to keep consistency level prioritized.
Only if the region is not available we would use the local stored data.


## Bids

The bid validator should be fair. And by fair it should prioritize and validate it based on the auction region status as much as possible.

We would have two scenarios for bid placement:

- **Same Region**: The bid is placed on an auction that is in the same region as the client.
- **Cross Region**: The bid is placed on an auction that is in a different region than the client.


### Same region Bids

- User place a bid in an auction that is in the same region
- Bid is validated immediately against:
	- **Auction time** and **bids** in the region system
- Bid is stored in the region database.

### Cross region bids

- User place a bid for an auction belong to another region.
- When **partition is not detected**:
	- Bid is sent to the cross region system to be validated.
	- Bid is saved locally in the region database.
- When **partition is detected**:
	- The current region system does a pre-validation using local auction metadata.
	- Bid becomes `Pending` status. Awaiting for final validation.

As soon as **partition is healed**:
- All pending bids are pushed to the auction's region to be re-validated.
- The bids are compared against bids that are in the auction's region system.

### Auction bids validation

- Only bids that were placed and validated in the same region of the auction, while the auction is still running, are able to win.
- In case the auction **ends** before a `Pending` cross-region bid is validated, that bid would become rejected. Even that was placed before the auction end.
- The final bid ordering is controlled by the system of the auction's region.

Taking into consideration the following scenario:
- A user in EU attempts to bid on a US auction
- A user in US attempts to bid on the same US auction
- The auction is scheduled to end during the partition

With this implementation and the scenario above, the result would be that the user in US would win the auction.

```mermaid
sequenceDiagram
	participant C as Client
	participant LR as Local  Region  System
	participant CR as Cross Region System

	C->>LR: Place Bid
	alt Same Region
		LR->>LR: Validate against auction and existing bids
		LR->>LR: Save bid with validated status
	else Cross Region
		alt No Partition
			LR->>CR: Forward bid to cross region system
			CR->>CR: Validate against auction and existing bids
			CR->>CR: Save bid with validated status
		else Partition Detected
			LR->>LR: Validate against local metadata
			alt Valid
				LR->>LR: Mark bid as Pending
			else Invalid
				LR->>LR: Mark bid as Rejected
			end
		end
	end
	alt After Partion Healed
		LR->>CR: Push Pending Bid
		CR->>CR: Validate against actual region bids
		alt Auction still active
			CR->>CR: Final ordering by region
		else Auction ended
			CR->>CR: Reject Bid
		end
	end
```

#### Design Principles
- **Auction region has the final say** in validation and ordering.
- **Predictability** once the auction ends and a winner is announced in the region, that’s the final result.

## Region Coordinator

Region coordinator is the responsible to manage the availability status of each region system.

When a partition is healed the region coordinator will trigger a background job processor.

This job will validate the local region bids that are pending to be validated against the associated auction region.