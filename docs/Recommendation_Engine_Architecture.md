# Makitii Recommendation Engine Architecture

## Overview

The Makitii recommendation engine is a sophisticated, multi-algorithm system designed to provide personalized ad recommendations while maintaining user privacy through anonymous tracking. The system combines collaborative filtering, content-based filtering, and location-based recommendations with intelligent caching and A/B testing capabilities.

## System Architecture

### High-Level Architecture

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   User Request  │────│  API Gateway    │────│ Recommendation  │
│                 │    │                 │    │    Service      │
└─────────────────┘    └─────────────────┘    └─────────────────┘
                                                       │
                       ┌────────────────────────────────┼────────────────────────────────┐
                       │                                │                                │
                       ▼                                ▼                                ▼
            ┌─────────────────┐              ┌─────────────────┐              ┌─────────────────┐
            │ A/B Testing     │              │ Cache Service   │              │ Session Service │
            │ Service         │              │                 │              │                 │
            └─────────────────┘              └─────────────────┘              └─────────────────┘
                       │
                       ▼
        ┌──────────────────────────────────────────────────────────────────┐
        │                 Algorithm Orchestration                         │
        └──────────────────────────────────────────────────────────────────┘
                       │
        ┌──────────────┼──────────────┬──────────────┬──────────────────────┐
        │              │              │              │                      │
        ▼              ▼              ▼              ▼                      ▼
┌─────────────┐ ┌─────────────┐ ┌─────────────┐ ┌─────────────┐ ┌─────────────────┐
│Collaborative│ │Content-Based│ │Location-Based│ │   Scoring   │ │   Diversification│
│  Filtering  │ │  Filtering  │ │  Filtering   │ │   Service   │ │     Service      │
└─────────────┘ └─────────────┘ └─────────────┘ └─────────────┘ └─────────────────┘
        │              │              │              │                      │
        └──────────────┼──────────────┼──────────────┼──────────────────────┘
                       │              │              │
                       ▼              ▼              ▼
                ┌─────────────────────────────────────────┐
                │           Result Aggregation            │
                └─────────────────────────────────────────┘
```

## Request Flow

### 1. Initial Request Processing

```mermaid
flowchart TD
    A[User Request] --> B{Session Token Provided?}
    B -->|Yes| C[Get/Create Anonymous Session]
    B -->|No| D[Anonymous Request]
    C --> E[Get A/B Test Assignments]
    D --> E
    E --> F[Apply Test Configuration]
    F --> G[Check Cache]
    G -->|Hit| H[Return Cached Results + Track Event]
    G -->|Miss| I[Generate Fresh Recommendations]
    I --> J[Cache Results]
    J --> K[Track A/B Test Event]
    K --> L[Return Response]
```

### 2. Anonymous Session Management

When a user makes their first recommendation request:

1. **Session Creation**: Generate unique anonymous session token
2. **Location Detection**: Capture IP-based location (country, city, region)
3. **User Agent Analysis**: Store browser/device information
4. **Expiration Setting**: Set session expiry (default: 90 days)

```csharp
// Session token format: anon_{guid}_{timestamp}
string sessionToken = $"anon_{Guid.NewGuid():N}_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
```

### 3. A/B Test Integration

Before generating recommendations, the system:

1. **Test Assignment**: Determines which A/B tests the user should participate in
2. **Configuration Application**: Modifies recommendation parameters based on test variant
3. **Event Tracking**: Records test participation and recommendation exposure

```csharp
// Example A/B test configurations
{
    "recommendation_algorithm_v1": {
        "control": { "collaborative_weight": 0.4, "content_weight": 0.3, "location_weight": 0.3 },
        "experiment": { "collaborative_weight": 0.6, "content_weight": 0.2, "location_weight": 0.2 }
    }
}
```

## Recommendation Algorithms

### 1. Collaborative Filtering

#### User-Based Collaborative Filtering
```
1. Find users with similar category interests using Jaccard similarity
2. Calculate cosine similarity for interest scores
3. Get ads viewed by similar users
4. Weight recommendations by user similarity scores
5. Apply dwell time boosting for engagement signals
```

#### Item-Based Collaborative Filtering
```
1. Get ads previously viewed by the user
2. Find users who viewed the same ads
3. Calculate Jaccard similarity between user sets
4. Recommend ads with high item-item similarity
```

**Algorithm Details:**
- **Similarity Calculation**: Cosine similarity for user vectors, Jaccard for item overlap
- **Neighbor Selection**: Top 10-20 most similar users/items
- **Score Weighting**: Combines similarity score with engagement metrics

### 2. Content-Based Filtering

Analyzes ad content similarity across multiple dimensions:

#### Similarity Factors (Weighted)
- **Category Match**: 40% weight - Same category gets highest score
- **Price Similarity**: 20% weight - Price deviation from average
- **Location Match**: 15% weight - Geographic proximity  
- **Text Similarity**: 20% weight - Title and description analysis using Jaccard index
- **Tag Overlap**: 5% weight - Common tags between ads

#### Text Analysis Process
```csharp
// Extract meaningful words (3+ characters, excluding stop words)
var words1 = ExtractWords(ad1.Title + " " + ad1.Description);
var words2 = ExtractWords(ad2.Title + " " + ad2.Description);

// Calculate Jaccard similarity
var similarity = intersection.Count / union.Count;
```

### 3. Location-Based Filtering

#### Three-Tier Location Strategy

**Tier 1: Exact Location Match (Score: 1.0)**
```csharp
if (userLocation.Equals(adLocation, StringComparison.OrdinalIgnoreCase))
    return 1.0m;
```

**Tier 2: Regional Match (Score: 0.8)**
```csharp
if (userLocation.Contains(adLocation) || adLocation.Contains(userLocation))
    return 0.8m;
```

**Tier 3: Distance-Based (Score: 0.1-0.7)**
```csharp
// Using Haversine formula for distance calculation
var distance = CalculateDistance(userLat, userLng, adLat, adLng);
var proximityScore = Math.Exp(-2.0 * (distance / maxDistance));
```

### 4. Scoring and Ranking System

#### Multi-Factor Scoring Formula
```
Final Score = (Algorithm Score × 40%) + 
              (User Interest × 30%) + 
              (Popularity × 20%) + 
              (Engagement × 20%) + 
              (Freshness × 15%) + 
              (Location Relevance × 15%)
```

#### Score Components Detail

**User Interest Score (30%)**
- Based on category interaction history
- Normalized from 0-100 scale to 0-1
- Higher scores for frequently browsed categories

**Popularity Score (20%)**
- Views count within recent time window (7 days)
- Normalized against maximum views in dataset
- Helps surface trending content

**Engagement Score (20%)**
- Views per day since creation
- Combines total views with recency factor
- Formula: `(viewsScore × 0.6) + (recencyScore × 0.4)`

**Freshness Score (15%)**
- Exponential decay based on ad age
- Formula: `Math.Pow(0.5, daysSinceCreation / 7.0)`
- Newer ads get significant boost

**Location Relevance (15%)**
- Geographic proximity scoring
- String-based matching with partial match support
- Coordinate-based distance calculation when available

#### Boosts and Penalties

**Positive Boosts:**
- Featured ads: +30% score multiplier
- Urgent ads: +20% score multiplier  
- New ads (< 1 day): +15% score multiplier

**Penalties:**
- Near expiration (< 3 days): -20% score multiplier
- Inactive status: Excluded entirely

### 5. Diversification Algorithm

Prevents recommendation clustering by:

1. **Category Distribution**: Max 20% from same category
2. **Score-Based Selection**: Prioritize highest scores within diversity constraints
3. **Fallback Strategy**: Fill remaining slots with best available recommendations

```csharp
var maxPerCategory = Math.Max(1, recommendations.Count / 5); // Max 20% from same category
foreach (var recommendation in sortedRecommendations)
{
    var categoryCount = diversifiedRecommendations.Count(r => r.Ad.CategoryId == recommendation.Ad.CategoryId);
    if (categoryCount < maxPerCategory || usedCategories.Count < 3)
    {
        diversifiedRecommendations.Add(recommendation);
    }
}
```

## Performance Optimization

### 1. Intelligent Caching Strategy

#### Cache Layers
- **L1**: In-Memory Cache (MemoryCache)
- **L2**: Future: Redis for distributed caching

#### Cache Expiration Policies
```csharp
var expiry = request.Type switch
{
    LocationBased => TimeSpan.FromMinutes(30),  // Location changes frequently
    Popular => TimeSpan.FromMinutes(5),         // Popular content changes fast
    Trending => TimeSpan.FromMinutes(10),       // Trending has medium volatility  
    _ => TimeSpan.FromMinutes(15)               // Default expiration
};
```

#### Cache Key Generation
```csharp
// Deterministic cache key based on request parameters
var keyData = new
{
    SessionToken = request.SessionToken ?? "anonymous",
    Type = request.Type,
    Limit = request.Limit,
    CategoryId = request.CategoryId,
    Location = request.Location,
    // ... other parameters
};
var cacheKey = $"rec:{ComputeSHA256Hash(JsonSerializer.Serialize(keyData))}";
```

### 2. Parallel Processing

```csharp
// Execute multiple algorithms concurrently
var collaborativeTask = GetCollaborativeRecommendationsAsync(request);
var contentBasedTask = GetContentBasedRecommendationsAsync(request);
var locationBasedTask = GetLocationBasedRecommendationsAsync(request);

await Task.WhenAll(collaborativeTask, contentBasedTask, locationBasedTask);
```

### 3. Database Optimization

- **Connection Pooling**: 128 concurrent connections
- **NoTracking Queries**: For read-only recommendation data
- **Selective Loading**: Include only required related data
- **Indexed Queries**: Optimized queries on session, category, and location fields

## A/B Testing Framework

### 1. Test Configuration

Tests are defined with:
- **Traffic Percentage**: What portion of users enter the test
- **Variant Weights**: Distribution between control and experiment groups
- **Configuration Overrides**: Algorithm parameter modifications

### 2. User Assignment

```csharp
// Consistent assignment using session token hash
var hash = ComputeHash(sessionToken);
var percentage = (BitConverter.ToUInt32(hash, 0) % 100) + 1;
var includeInTest = percentage <= trafficPercentage;

// Variant assignment using combined hash
var combinedInput = $"{sessionToken}:{testId}";
var variantHash = ComputeHash(combinedInput);
// Deterministic variant selection based on hash
```

### 3. Event Tracking

The system automatically tracks:
- **Recommendation Shown**: When recommendations are displayed
- **Recommendation Clicked**: When user clicks on a recommendation
- **Conversion**: When user performs desired action

### 4. Metrics Collection

Key metrics calculated:
- **Click-Through Rate (CTR)**: Clicks / Impressions
- **Conversion Rate**: Conversions / Impressions  
- **Engagement Score**: Average time spent with recommendations
- **Session Duration**: Time spent in session after recommendations

## Privacy and Security

### 1. Anonymous Tracking
- **No PII Collection**: Only anonymous session tokens
- **IP Anonymization**: Store only country/city, not full IP
- **Automatic Expiration**: Sessions expire after 90 days
- **GDPR Compliance**: Right to deletion via session token

### 2. Data Protection
- **Token Security**: Cryptographically strong session tokens
- **Access Control**: Repository pattern with controlled data access
- **Audit Logging**: Comprehensive logging for debugging without PII

### 3. User Consent
- **Opt-in Tracking**: Requires explicit session token provision
- **Graceful Degradation**: Works without tracking for anonymous users
- **Transparent Operation**: Clear documentation of data usage

## Monitoring and Analytics

### 1. Performance Metrics
- **Response Time**: P50, P95, P99 latencies
- **Cache Hit Rate**: Percentage of requests served from cache
- **Algorithm Performance**: Success rate per algorithm type
- **Database Performance**: Query execution times

### 2. Business Metrics
- **Recommendation CTR**: Click-through rates by algorithm
- **User Engagement**: Session duration and page views
- **Conversion Tracking**: Business goal completion
- **A/B Test Performance**: Variant comparison metrics

### 3. System Health
- **Error Rates**: Failed recommendation generations
- **Service Availability**: Uptime and error monitoring
- **Resource Usage**: Memory, CPU, database connections
- **Alert Thresholds**: Automated alerting for issues

## Configuration and Deployment

### 1. Environment Configuration
```json
{
  "RecommendationEngine": {
    "DefaultLimit": 10,
    "MaxLimit": 100,
    "CacheExpiration": "00:15:00",
    "SessionExpiration": "90.00:00:00",
    "EnableABTesting": true,
    "EnableCaching": true
  }
}
```

### 2. Algorithm Weights
```json
{
  "AlgorithmWeights": {
    "Collaborative": 0.4,
    "ContentBased": 0.3,
    "LocationBased": 0.3
  },
  "ScoringWeights": {
    "UserInterest": 0.3,
    "Popularity": 0.2,
    "Engagement": 0.2,
    "Freshness": 0.15,
    "LocationRelevance": 0.15
  }
}
```

### 3. Deployment Considerations
- **Database Migrations**: Ensure anonymous tracking tables exist
- **Cache Warming**: Pre-populate frequently accessed recommendations
- **Gradual Rollout**: Use feature flags for new algorithm deployment
- **Monitoring Setup**: Configure alerts and dashboards

## Future Enhancements

### 1. Advanced Algorithms
- **Deep Learning Models**: Neural collaborative filtering
- **Real-Time Learning**: Online learning algorithms
- **Multi-Armed Bandits**: Dynamic algorithm selection
- **Reinforcement Learning**: Adaptive recommendation strategies

### 2. Infrastructure Improvements
- **Distributed Caching**: Redis cluster for scalability
- **Message Queues**: Asynchronous recommendation generation
- **CDN Integration**: Global recommendation caching
- **Microservices**: Split algorithms into separate services

### 3. Business Features
- **Seasonal Adjustments**: Holiday and event-based recommendations
- **Inventory Awareness**: Consider ad availability and age
- **Price Optimization**: Dynamic pricing-based recommendations
- **Cross-Platform Sync**: Sync anonymous sessions across devices

## Troubleshooting Guide

### Common Issues
1. **Low CTR**: Check algorithm weights and scoring parameters
2. **High Latency**: Verify cache hit rates and database performance
3. **Poor Diversity**: Adjust diversification algorithm parameters
4. **Cache Misses**: Review cache key generation and expiration policies

### Debug Endpoints
- `GET /api/recommendations/debug/{sessionToken}` - Session analysis
- `GET /api/recommendations/ab-tests/{testId}/assignments` - Test assignments
- `GET /api/recommendations/cache/stats` - Cache performance metrics

This recommendation engine provides a robust, scalable, and privacy-conscious solution for personalized ad recommendations while maintaining excellent performance and user experience.