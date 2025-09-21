using Microsoft.EntityFrameworkCore;
using Makitii.Application.Common.Interfaces;
using Makitii.Domain.Common;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;
using Makitii.Infrastructure.Data;

namespace Makitii.Infrastructure.Data.Repositories
{
    public class OrganizationRequestRepository : IOrganizationRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public OrganizationRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Basic CRUD operations
        public async Task<Result<OrganizationRequest?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var request = await _context.OrganizationRequests
                    .Include(r => r.User)
                    .Include(r => r.ApprovedOrganization)
                    .Where(r => !r.IsDeleted)
                    .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

                return Result<OrganizationRequest?>.Success(request);
            }
            catch (Exception ex)
            {
                return Result<OrganizationRequest?>.Failure($"Failed to retrieve organization request: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<OrganizationRequest>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var requests = await _context.OrganizationRequests
                    .Include(r => r.User)
                    .Include(r => r.ApprovedOrganization)
                    .Where(r => !r.IsDeleted)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToListAsync(cancellationToken);

                return Result<IEnumerable<OrganizationRequest>>.Success(requests);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<OrganizationRequest>>.Failure($"Failed to retrieve organization requests: {ex.Message}");
            }
        }

        public async Task<Result<OrganizationRequest>> CreateAsync(OrganizationRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _context.OrganizationRequests.AddAsync(request, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                // Reload with includes
                var result = await GetByIdAsync(request.Id, cancellationToken);
                return result.IsSuccess 
                    ? Result<OrganizationRequest>.Success(result.Value!) 
                    : Result<OrganizationRequest>.Failure(result.Error);
            }
            catch (Exception ex)
            {
                return Result<OrganizationRequest>.Failure($"Failed to create organization request: {ex.Message}");
            }
        }

        public async Task<Result<OrganizationRequest>> UpdateAsync(OrganizationRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _context.OrganizationRequests.Update(request);
                await _context.SaveChangesAsync(cancellationToken);

                // Reload with includes
                var result = await GetByIdAsync(request.Id, cancellationToken);
                return result.IsSuccess 
                    ? Result<OrganizationRequest>.Success(result.Value!) 
                    : Result<OrganizationRequest>.Failure(result.Error);
            }
            catch (Exception ex)
            {
                return Result<OrganizationRequest>.Failure($"Failed to update organization request: {ex.Message}");
            }
        }

        public async Task<Result> DeleteAsync(Guid id, string deletedBy, CancellationToken cancellationToken = default)
        {
            try
            {
                var request = await _context.OrganizationRequests
                    .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, cancellationToken);

                if (request == null)
                    return Result.Failure("Organization request not found");

                request.IsDeleted = true;
                request.DeletedAt = DateTime.UtcNow;
                request.DeletedBy = deletedBy;

                await _context.SaveChangesAsync(cancellationToken);
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure($"Failed to delete organization request: {ex.Message}");
            }
        }

        // User-specific operations
        public async Task<Result<OrganizationRequest?>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var request = await _context.OrganizationRequests
                    .Include(r => r.User)
                    .Include(r => r.ApprovedOrganization)
                    .Where(r => !r.IsDeleted && r.UserId == userId)
                    .OrderByDescending(r => r.CreatedAt)
                    .FirstOrDefaultAsync(cancellationToken);

                return Result<OrganizationRequest?>.Success(request);
            }
            catch (Exception ex)
            {
                return Result<OrganizationRequest?>.Failure($"Failed to retrieve user organization request: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<OrganizationRequest>>> GetByUserIdAllAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var requests = await _context.OrganizationRequests
                    .Include(r => r.User)
                    .Include(r => r.ApprovedOrganization)
                    .Where(r => !r.IsDeleted && r.UserId == userId)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToListAsync(cancellationToken);

                return Result<IEnumerable<OrganizationRequest>>.Success(requests);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<OrganizationRequest>>.Failure($"Failed to retrieve user organization requests: {ex.Message}");
            }
        }

        // Status-based queries
        public async Task<Result<IEnumerable<OrganizationRequest>>> GetByStatusAsync(OrganizationRequestStatus status, CancellationToken cancellationToken = default)
        {
            try
            {
                var requests = await _context.OrganizationRequests
                    .Include(r => r.User)
                    .Include(r => r.ApprovedOrganization)
                    .Where(r => !r.IsDeleted && r.Status == status)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToListAsync(cancellationToken);

                return Result<IEnumerable<OrganizationRequest>>.Success(requests);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<OrganizationRequest>>.Failure($"Failed to retrieve organization requests by status: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<OrganizationRequest>>> GetPendingRequestsAsync(CancellationToken cancellationToken = default)
        {
            return await GetByStatusAsync(OrganizationRequestStatus.Pending, cancellationToken);
        }

        // Search and pagination
        public async Task<Result<(IEnumerable<OrganizationRequest> Requests, int TotalCount)>> GetPaginatedAsync(
            int page,
            int limit,
            string? search = null,
            OrganizationRequestStatus? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? sortBy = null,
            string? sortOrder = "desc",
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _context.OrganizationRequests
                    .Include(r => r.User)
                    .Include(r => r.ApprovedOrganization)
                    .Where(r => !r.IsDeleted);

                // Apply filters
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(r => r.OrganizationName.Contains(search) || 
                                           r.Description.Contains(search) ||
                                           r.User.FirstName.Contains(search) ||
                                           r.User.LastName.Contains(search) ||
                                           r.User.Email.Contains(search));
                }

                if (status.HasValue)
                {
                    query = query.Where(r => r.Status == status.Value);
                }

                if (fromDate.HasValue)
                {
                    query = query.Where(r => r.CreatedAt >= fromDate.Value);
                }

                if (toDate.HasValue)
                {
                    query = query.Where(r => r.CreatedAt <= toDate.Value);
                }

                // Apply sorting
                query = sortBy?.ToLower() switch
                {
                    "organizationname" => sortOrder?.ToLower() == "asc" 
                        ? query.OrderBy(r => r.OrganizationName)
                        : query.OrderByDescending(r => r.OrganizationName),
                    "status" => sortOrder?.ToLower() == "asc" 
                        ? query.OrderBy(r => r.Status)
                        : query.OrderByDescending(r => r.Status),
                    "user" => sortOrder?.ToLower() == "asc" 
                        ? query.OrderBy(r => r.User.FirstName).ThenBy(r => r.User.LastName)
                        : query.OrderByDescending(r => r.User.FirstName).ThenByDescending(r => r.User.LastName),
                    "reviewedat" => sortOrder?.ToLower() == "asc" 
                        ? query.OrderBy(r => r.ReviewedAt)
                        : query.OrderByDescending(r => r.ReviewedAt),
                    _ => sortOrder?.ToLower() == "asc" 
                        ? query.OrderBy(r => r.CreatedAt)
                        : query.OrderByDescending(r => r.CreatedAt)
                };

                var totalCount = await query.CountAsync(cancellationToken);

                var requests = await query
                    .Skip((page - 1) * limit)
                    .Take(limit)
                    .ToListAsync(cancellationToken);

                return Result<(IEnumerable<OrganizationRequest>, int)>.Success((requests, totalCount));
            }
            catch (Exception ex)
            {
                return Result<(IEnumerable<OrganizationRequest>, int)>.Failure($"Failed to retrieve paginated organization requests: {ex.Message}");
            }
        }

        // Statistics
        public async Task<Result<int>> GetTotalCountAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var count = await _context.OrganizationRequests
                    .CountAsync(r => !r.IsDeleted, cancellationToken);
                return Result<int>.Success(count);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Failed to get total organization request count: {ex.Message}");
            }
        }

        public async Task<Result<int>> GetPendingCountAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var count = await _context.OrganizationRequests
                    .CountAsync(r => !r.IsDeleted && r.Status == OrganizationRequestStatus.Pending, cancellationToken);
                return Result<int>.Success(count);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Failed to get pending organization request count: {ex.Message}");
            }
        }

        public async Task<Result<int>> GetApprovedCountAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var count = await _context.OrganizationRequests
                    .CountAsync(r => !r.IsDeleted && r.Status == OrganizationRequestStatus.Approved, cancellationToken);
                return Result<int>.Success(count);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Failed to get approved organization request count: {ex.Message}");
            }
        }

        public async Task<Result<int>> GetRejectedCountAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var count = await _context.OrganizationRequests
                    .CountAsync(r => !r.IsDeleted && r.Status == OrganizationRequestStatus.Rejected, cancellationToken);
                return Result<int>.Success(count);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Failed to get rejected organization request count: {ex.Message}");
            }
        }

        // Validation helpers
        public async Task<Result<bool>> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var exists = await _context.OrganizationRequests
                    .AnyAsync(r => r.Id == id && !r.IsDeleted, cancellationToken);
                return Result<bool>.Success(exists);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to check organization request existence: {ex.Message}");
            }
        }

        public async Task<Result<bool>> UserHasPendingRequestAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var hasPending = await _context.OrganizationRequests
                    .AnyAsync(r => !r.IsDeleted && 
                                 r.UserId == userId && 
                                 r.Status == OrganizationRequestStatus.Pending, cancellationToken);
                return Result<bool>.Success(hasPending);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to check user pending organization request: {ex.Message}");
            }
        }

        public async Task<Result<bool>> OrganizationNameExistsInPendingAsync(string organizationName, CancellationToken cancellationToken = default)
        {
            try
            {
                var exists = await _context.OrganizationRequests
                    .AnyAsync(r => !r.IsDeleted && 
                                 r.Status == OrganizationRequestStatus.Pending &&
                                 r.OrganizationName.ToLower() == organizationName.ToLower(), cancellationToken);
                return Result<bool>.Success(exists);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to check organization name in pending requests: {ex.Message}");
            }
        }
    }
}