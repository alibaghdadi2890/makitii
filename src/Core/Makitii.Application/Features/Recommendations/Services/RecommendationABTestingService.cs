using Microsoft.Extensions.Logging;
using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Domain.Common;
using System.Security.Cryptography;
using System.Text;

namespace Makitii.Application.Features.Recommendations.Services
{
    public class RecommendationABTestingService : IRecommendationABTestingService
    {
        private readonly ILogger<RecommendationABTestingService> _logger;
        
        // A/B test configurations - in production these would come from a configuration service
        private readonly Dictionary<string, ABTestConfig> _activeTests = new()
        {
            {
                "recommendation_algorithm_v1", new ABTestConfig
                {
                    TestId = "recommendation_algorithm_v1",
                    Name = "Recommendation Algorithm Test",
                    Description = "Testing different algorithm weightings",
                    IsActive = true,
                    TrafficPercentage = 50, // 50% traffic
                    Variants = new Dictionary<string, ABTestVariant>
                    {
                        { "control", new ABTestVariant { Name = "Control", Weight = 50, Configuration = new Dictionary<string, object> { { "algorithm", "mixed" }, { "collaborative_weight", 0.4 }, { "content_weight", 0.3 }, { "location_weight", 0.3 } } } },
                        { "experiment", new ABTestVariant { Name = "Enhanced Collaborative", Weight = 50, Configuration = new Dictionary<string, object> { { "algorithm", "mixed" }, { "collaborative_weight", 0.6 }, { "content_weight", 0.2 }, { "location_weight", 0.2 } } } }
                    }
                }
            },
            {
                "recommendation_limit_test", new ABTestConfig
                {
                    TestId = "recommendation_limit_test",
                    Name = "Recommendation Limit Test",
                    Description = "Testing different numbers of recommendations",
                    IsActive = true,
                    TrafficPercentage = 30, // 30% traffic
                    Variants = new Dictionary<string, ABTestVariant>
                    {
                        { "standard", new ABTestVariant { Name = "Standard (10)", Weight = 50, Configuration = new Dictionary<string, object> { { "limit_multiplier", 1.0 } } } },
                        { "extended", new ABTestVariant { Name = "Extended (15)", Weight = 50, Configuration = new Dictionary<string, object> { { "limit_multiplier", 1.5 } } } }
                    }
                }
            }
        };

        public RecommendationABTestingService(ILogger<RecommendationABTestingService> logger)
        {
            _logger = logger;
        }

        public async Task<Result<ABTestAssignment>> AssignToTestAsync(string sessionToken, string testId)
        {
            try
            {
                if (!_activeTests.TryGetValue(testId, out var testConfig))
                {
                    return Result<ABTestAssignment>.Failure($"Test '{testId}' not found");
                }

                if (!testConfig.IsActive)
                {
                    return Result<ABTestAssignment>.Failure($"Test '{testId}' is not active");
                }

                // Determine if user should be included in this test
                var includeInTest = ShouldIncludeInTest(sessionToken, testConfig.TrafficPercentage);
                if (!includeInTest)
                {
                    return Result<ABTestAssignment>.Success(new ABTestAssignment
                    {
                        TestId = testId,
                        VariantId = "control",
                        VariantName = "Control (Not in test)",
                        IsInTest = false,
                        Configuration = new Dictionary<string, object>()
                    });
                }

                // Assign to variant
                var variant = AssignToVariant(sessionToken, testConfig);
                
                var assignment = new ABTestAssignment
                {
                    TestId = testId,
                    VariantId = variant.Key,
                    VariantName = variant.Value.Name,
                    IsInTest = true,
                    Configuration = variant.Value.Configuration,
                    AssignedAt = DateTime.UtcNow
                };

                _logger.LogInformation("Assigned session {SessionToken} to test {TestId}, variant {VariantId}", 
                    sessionToken, testId, variant.Key);

                return Result<ABTestAssignment>.Success(assignment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning session {SessionToken} to test {TestId}", sessionToken, testId);
                return Result<ABTestAssignment>.Failure($"Failed to assign to test: {ex.Message}");
            }
        }

        public async Task<Result<RecommendationRequest>> ApplyTestConfigurationAsync(
            RecommendationRequest originalRequest, 
            List<ABTestAssignment> assignments)
        {
            try
            {
                var modifiedRequest = new RecommendationRequest
                {
                    SessionToken = originalRequest.SessionToken,
                    UserId = originalRequest.UserId,
                    Limit = originalRequest.Limit,
                    Type = originalRequest.Type,
                    CategoryId = originalRequest.CategoryId,
                    Location = originalRequest.Location,
                    MaxPrice = originalRequest.MaxPrice,
                    MinPrice = originalRequest.MinPrice,
                    ExcludeAdIds = originalRequest.ExcludeAdIds,
                    IncludeMetadata = originalRequest.IncludeMetadata
                };

                // Apply configurations from active test assignments
                foreach (var assignment in assignments.Where(a => a.IsInTest))
                {
                    await ApplyVariantConfigurationAsync(modifiedRequest, assignment);
                }

                return Result<RecommendationRequest>.Success(modifiedRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error applying test configuration to request");
                return Result<RecommendationRequest>.Failure($"Failed to apply test configuration: {ex.Message}");
            }
        }

        public async Task<Result<List<ABTestAssignment>>> GetActiveTestAssignmentsAsync(string sessionToken)
        {
            try
            {
                var assignments = new List<ABTestAssignment>();

                foreach (var testConfig in _activeTests.Values.Where(t => t.IsActive))
                {
                    var assignmentResult = await AssignToTestAsync(sessionToken, testConfig.TestId);
                    if (assignmentResult.IsSuccess)
                    {
                        assignments.Add(assignmentResult.Value);
                    }
                }

                _logger.LogDebug("Retrieved {Count} test assignments for session {SessionToken}", 
                    assignments.Count, sessionToken);

                return Result<List<ABTestAssignment>>.Success(assignments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active test assignments for session {SessionToken}", sessionToken);
                return Result<List<ABTestAssignment>>.Failure($"Failed to get test assignments: {ex.Message}");
            }
        }

        public async Task<Result> RecordTestEventAsync(TestEventData eventData)
        {
            try
            {
                // In a production system, this would record to a data store for analysis
                _logger.LogInformation("Test event recorded: {TestId}, {VariantId}, {EventType}, {SessionToken}",
                    eventData.TestId, eventData.VariantId, eventData.EventType, eventData.SessionToken);

                // Here you would typically:
                // 1. Store the event in a database
                // 2. Update metrics in real-time
                // 3. Send to analytics service
                // 4. Trigger alerts if needed

                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error recording test event");
                return Result.Failure($"Failed to record test event: {ex.Message}");
            }
        }

        public Task<Result<Dictionary<string, ABTestMetrics>>> GetTestMetricsAsync(string testId, DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                // In a production system, this would query actual metrics from a data store
                // For demo purposes, returning sample metrics
                
                if (!_activeTests.ContainsKey(testId))
                {
                    return Task.FromResult(Result<Dictionary<string, ABTestMetrics>>.Failure($"Test '{testId}' not found"));
                }

                var metrics = new Dictionary<string, ABTestMetrics>();

                // Sample metrics - in production these would be calculated from real data
                metrics["control"] = new ABTestMetrics
                {
                    VariantId = "control",
                    TotalSessions = 1000,
                    TotalRecommendations = 10000,
                    ClickThroughRate = 0.12m,
                    ConversionRate = 0.03m,
                    EngagementScore = 0.75m,
                    AverageSessionDuration = TimeSpan.FromMinutes(8.5)
                };

                metrics["experiment"] = new ABTestMetrics
                {
                    VariantId = "experiment", 
                    TotalSessions = 980,
                    TotalRecommendations = 9800,
                    ClickThroughRate = 0.15m,
                    ConversionRate = 0.035m,
                    EngagementScore = 0.82m,
                    AverageSessionDuration = TimeSpan.FromMinutes(9.2)
                };

                _logger.LogInformation("Retrieved test metrics for test {TestId}", testId);

                return Task.FromResult(Result<Dictionary<string, ABTestMetrics>>.Success(metrics));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting test metrics for test {TestId}", testId);
                return Task.FromResult(Result<Dictionary<string, ABTestMetrics>>.Failure($"Failed to get test metrics: {ex.Message}"));
            }
        }

        public Task<Result<List<ABTestConfig>>> GetActiveTestsAsync()
        {
            try
            {
                var activeTests = _activeTests.Values.Where(t => t.IsActive).ToList();
                return Task.FromResult(Result<List<ABTestConfig>>.Success(activeTests));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active tests");
                return Task.FromResult(Result<List<ABTestConfig>>.Failure($"Failed to get active tests: {ex.Message}"));
            }
        }

        private bool ShouldIncludeInTest(string sessionToken, int trafficPercentage)
        {
            // Use hash of session token to get consistent assignment
            var hash = ComputeHash(sessionToken);
            var hashInt = BitConverter.ToUInt32(hash, 0);
            var percentage = (hashInt % 100) + 1; // 1-100
            
            return percentage <= trafficPercentage;
        }

        private KeyValuePair<string, ABTestVariant> AssignToVariant(string sessionToken, ABTestConfig testConfig)
        {
            // Use hash of session token + test ID for consistent variant assignment
            var combinedInput = $"{sessionToken}:{testConfig.TestId}";
            var hash = ComputeHash(combinedInput);
            var hashInt = BitConverter.ToUInt32(hash, 0);
            
            var totalWeight = testConfig.Variants.Values.Sum(v => v.Weight);
            var targetWeight = (hashInt % totalWeight) + 1;
            
            var currentWeight = 0;
            foreach (var variant in testConfig.Variants)
            {
                currentWeight += variant.Value.Weight;
                if (targetWeight <= currentWeight)
                {
                    return variant;
                }
            }
            
            // Fallback to first variant
            return testConfig.Variants.First();
        }

        private async Task ApplyVariantConfigurationAsync(RecommendationRequest request, ABTestAssignment assignment)
        {
            var config = assignment.Configuration;

            // Apply algorithm type override
            if (config.TryGetValue("algorithm", out var algorithmObj) && algorithmObj is string algorithm)
            {
                if (Enum.TryParse<RecommendationType>(algorithm, true, out var recommendationType))
                {
                    request.Type = recommendationType;
                }
            }

            // Apply limit multiplier
            if (config.TryGetValue("limit_multiplier", out var multiplierObj) && multiplierObj is double multiplier)
            {
                request.Limit = (int)(request.Limit * multiplier);
            }

            // Store test assignment info in metadata (if request supports it)
            // This allows downstream services to know about the test assignment
            
            await Task.CompletedTask; // Placeholder for async operations
        }

        private static byte[] ComputeHash(string input)
        {
            return SHA256.HashData(Encoding.UTF8.GetBytes(input));
        }
    }
}