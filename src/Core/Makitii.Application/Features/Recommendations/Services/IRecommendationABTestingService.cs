using Makitii.Application.Features.Recommendations.DTOs;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.Recommendations.Services
{
    public interface IRecommendationABTestingService
    {
        /// <summary>
        /// Assigns a user session to an A/B test variant
        /// </summary>
        /// <param name="sessionToken">The user session token</param>
        /// <param name="testId">The A/B test identifier</param>
        /// <returns>Test assignment information</returns>
        Task<Result<ABTestAssignment>> AssignToTestAsync(string sessionToken, string testId);

        /// <summary>
        /// Applies A/B test configurations to a recommendation request
        /// </summary>
        /// <param name="originalRequest">The original recommendation request</param>
        /// <param name="assignments">List of active test assignments</param>
        /// <returns>Modified recommendation request with test configurations applied</returns>
        Task<Result<RecommendationRequest>> ApplyTestConfigurationAsync(
            RecommendationRequest originalRequest, 
            List<ABTestAssignment> assignments);

        /// <summary>
        /// Gets all active test assignments for a user session
        /// </summary>
        /// <param name="sessionToken">The user session token</param>
        /// <returns>List of test assignments</returns>
        Task<Result<List<ABTestAssignment>>> GetActiveTestAssignmentsAsync(string sessionToken);

        /// <summary>
        /// Records an A/B test event for analytics
        /// </summary>
        /// <param name="eventData">The event data to record</param>
        /// <returns>Success result if event was recorded</returns>
        Task<Result> RecordTestEventAsync(TestEventData eventData);

        /// <summary>
        /// Gets performance metrics for an A/B test
        /// </summary>
        /// <param name="testId">The test identifier</param>
        /// <param name="startDate">Optional start date filter</param>
        /// <param name="endDate">Optional end date filter</param>
        /// <returns>Dictionary of variant metrics</returns>
        Task<Result<Dictionary<string, ABTestMetrics>>> GetTestMetricsAsync(
            string testId, 
            DateTime? startDate = null, 
            DateTime? endDate = null);

        /// <summary>
        /// Gets list of all active A/B tests
        /// </summary>
        /// <returns>List of active test configurations</returns>
        Task<Result<List<ABTestConfig>>> GetActiveTestsAsync();
    }
}