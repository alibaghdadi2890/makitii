using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.AnonymousTracking.DTOs;
using Makitii.Application.Features.AnonymousTracking.Mapping;
using Makitii.Domain.Common;

namespace Makitii.Application.Features.AnonymousTracking.Services
{
    public class AnonymousInterestService : IAnonymousInterestService
    {
        private readonly IAnonymousSessionRepository _sessionRepository;
        private readonly IAnonymousInterestRepository _interestRepository;
        private readonly IAnonymousActivityRepository _activityRepository;

        public AnonymousInterestService(
            IAnonymousSessionRepository sessionRepository,
            IAnonymousInterestRepository interestRepository,
            IAnonymousActivityRepository activityRepository)
        {
            _sessionRepository = sessionRepository;
            _interestRepository = interestRepository;
            _activityRepository = activityRepository;
        }

        public async Task<Result<UserInterestProfileDto>> GetUserInterestProfileAsync(string sessionToken)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (session == null)
                {
                    return Result<UserInterestProfileDto>.Failure("Session not found");
                }

                var interests = await _interestRepository.GetBySessionIdAsync(session.Id);
                var interestDtos = interests.Select(i => i.ToAnonymousInterestDto()).ToList();

                var profile = new UserInterestProfileDto
                {
                    SessionToken = sessionToken,
                    Interests = interestDtos,
                    TopCategoryNames = interestDtos.OrderByDescending(i => i.InterestScore)
                                                  .Take(5)
                                                  .Select(i => i.CategoryName)
                                                  .ToList(),
                    TotalInterestScore = interestDtos.Sum(i => i.InterestScore),
                    LastUpdated = interests.Any() ? interests.Max(i => i.LastInteractionAt) : session.CreatedAt
                };

                return Result<UserInterestProfileDto>.Success(profile);
            }
            catch (Exception ex)
            {
                return Result<UserInterestProfileDto>.Failure($"Failed to get user interest profile: {ex.Message}");
            }
        }

        public async Task<Result<AnonymousInterestDto>> UpdateInterestAsync(UpdateInterestRequest request)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(request.SessionToken);
                if (session == null)
                {
                    return Result<AnonymousInterestDto>.Failure("Session not found");
                }

                await _interestRepository.IncrementInteractionAsync(session.Id, request.CategoryId, request.ScoreIncrement);
                
                var updatedInterest = await _interestRepository.GetBySessionAndCategoryAsync(session.Id, request.CategoryId);
                if (updatedInterest == null)
                {
                    return Result<AnonymousInterestDto>.Failure("Failed to update interest");
                }

                return Result<AnonymousInterestDto>.Success(updatedInterest.ToAnonymousInterestDto());
            }
            catch (Exception ex)
            {
                return Result<AnonymousInterestDto>.Failure($"Failed to update interest: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<AnonymousInterestDto>>> GetTopInterestsAsync(string sessionToken, int limit = 10)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (session == null)
                {
                    return Result<IEnumerable<AnonymousInterestDto>>.Failure("Session not found");
                }

                var interests = await _interestRepository.GetBySessionIdAsync(session.Id);
                var topInterests = interests.OrderByDescending(i => i.InterestScore)
                                           .Take(limit)
                                           .Select(i => i.ToAnonymousInterestDto());

                return Result<IEnumerable<AnonymousInterestDto>>.Success(topInterests);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<AnonymousInterestDto>>.Failure($"Failed to get top interests: {ex.Message}");
            }
        }

        public async Task<Result<Dictionary<Guid, decimal>>> GetCategoryAffinityScoresAsync(string sessionToken)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (session == null)
                {
                    return Result<Dictionary<Guid, decimal>>.Failure("Session not found");
                }

                var scores = await _interestRepository.GetUserInterestScoresAsync(session.Id);
                return Result<Dictionary<Guid, decimal>>.Success(scores);
            }
            catch (Exception ex)
            {
                return Result<Dictionary<Guid, decimal>>.Failure($"Failed to get category affinity scores: {ex.Message}");
            }
        }

        public async Task<Result> RecalculateInterestScoresAsync(string sessionToken)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (session == null)
                {
                    return Result.Failure("Session not found");
                }

                // Get activity data for recalculation
                var categoryInteractions = await _activityRepository.GetCategoryInteractionCountsAsync(session.Id);
                
                // Recalculate interest scores based on activity patterns
                foreach (var interaction in categoryInteractions)
                {
                    var categoryId = interaction.Key;
                    var activityCount = interaction.Value;
                    
                    // Get existing interest or create new one
                    var existingInterest = await _interestRepository.GetBySessionAndCategoryAsync(session.Id, categoryId);
                    
                    // Calculate new score based on activity patterns
                    var newScore = CalculateInterestScore(activityCount);
                    
                    if (existingInterest != null)
                    {
                        existingInterest.InterestScore = newScore;
                        existingInterest.LastInteractionAt = DateTime.UtcNow;
                        existingInterest.UpdatedAt = DateTime.UtcNow;
                        existingInterest.UpdatedBy = "interest_recalculation";
                        await _interestRepository.UpdateAsync(existingInterest);
                    }
                    else
                    {
                        await _interestRepository.IncrementInteractionAsync(session.Id, categoryId, newScore);
                    }
                }

                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure($"Failed to recalculate interest scores: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<string>>> GetSimilarUsersAsync(string sessionToken, int limit = 50)
        {
            try
            {
                var session = await _sessionRepository.GetByTokenAsync(sessionToken);
                if (session == null)
                {
                    return Result<IEnumerable<string>>.Failure("Session not found");
                }

                // Get similar user sessions based on shared category interests
                var userInterests = await _interestRepository.GetBySessionIdAsync(session.Id);
                var userCategoryIds = userInterests.Select(i => i.CategoryId).ToList();

                if (!userCategoryIds.Any())
                {
                    return Result<IEnumerable<string>>.Success(new List<string>());
                }

                // This is a simplified similarity calculation
                // In a real-world scenario, you might use more sophisticated algorithms like cosine similarity
                var similarSessionTokens = new List<string>();

                // Find sessions with overlapping category interests
                foreach (var categoryId in userCategoryIds)
                {
                    var otherInterests = await _interestRepository.GetTopInterestsByCategoryAsync(categoryId, limit * 2);
                    var otherSessionTokens = otherInterests
                        .Where(i => i.AnonymousSessionId != session.Id)
                        .Select(i => i.AnonymousSession?.SessionToken)
                        .Where(t => !string.IsNullOrEmpty(t))
                        .Select(t => t!)
                        .Take(limit);

                    similarSessionTokens.AddRange(otherSessionTokens);
                }

                var uniqueSimilarTokens = similarSessionTokens.Distinct().Take(limit);
                return Result<IEnumerable<string>>.Success(uniqueSimilarTokens);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<string>>.Failure($"Failed to get similar users: {ex.Message}");
            }
        }

        public async Task<Result> CleanupOldInterestsAsync(int retentionDays = 180)
        {
            try
            {
                var cutoffDate = DateTime.UtcNow.AddDays(-retentionDays);
                await _interestRepository.DeleteOldInterestsAsync(cutoffDate);
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure($"Failed to cleanup old interests: {ex.Message}");
            }
        }

        private static decimal CalculateInterestScore(int activityCount)
        {
            // Simple scoring algorithm - can be enhanced with more sophisticated calculations
            // Consider factors like recency, activity type weights, etc.
            return activityCount * 1.0m + (activityCount > 5 ? 5.0m : 0) + (activityCount > 10 ? 10.0m : 0);
        }
    }
}