using Microsoft.EntityFrameworkCore;
using Makitii.Application.Common.Interfaces;
using Makitii.Domain.Common;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;
using Makitii.Infrastructure.Data;

namespace Makitii.Infrastructure.Data.Repositories
{
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly ApplicationDbContext _context;

        public OrganizationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Organization CRUD operations
        public async Task<Result<Organization?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var organization = await _context.Organizations
                    .Include(o => o.Members)
                        .ThenInclude(m => m.User)
                    .Where(o => !o.IsDeleted)
                    .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

                return Result<Organization?>.Success(organization);
            }
            catch (Exception ex)
            {
                return Result<Organization?>.Failure($"Failed to retrieve organization: {ex.Message}");
            }
        }

        public async Task<Result<Organization?>> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            try
            {
                var organization = await _context.Organizations
                    .Include(o => o.Members)
                        .ThenInclude(m => m.User)
                    .Where(o => !o.IsDeleted)
                    .FirstOrDefaultAsync(o => o.Name.ToLower() == name.ToLower(), cancellationToken);

                return Result<Organization?>.Success(organization);
            }
            catch (Exception ex)
            {
                return Result<Organization?>.Failure($"Failed to retrieve organization by name: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<Organization>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var organizations = await _context.Organizations
                    .Include(o => o.Members)
                        .ThenInclude(m => m.User)
                    .Where(o => !o.IsDeleted)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToListAsync(cancellationToken);

                return Result<IEnumerable<Organization>>.Success(organizations);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<Organization>>.Failure($"Failed to retrieve organizations: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<Organization>>> GetByStatusAsync(OrganizationStatus status, CancellationToken cancellationToken = default)
        {
            try
            {
                var organizations = await _context.Organizations
                    .Include(o => o.Members)
                        .ThenInclude(m => m.User)
                    .Where(o => !o.IsDeleted && o.Status == status)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToListAsync(cancellationToken);

                return Result<IEnumerable<Organization>>.Success(organizations);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<Organization>>.Failure($"Failed to retrieve organizations by status: {ex.Message}");
            }
        }

        public async Task<Result<Organization>> CreateAsync(Organization organization, CancellationToken cancellationToken = default)
        {
            try
            {
                await _context.Organizations.AddAsync(organization, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                // Reload with includes
                var result = await GetByIdAsync(organization.Id, cancellationToken);
                return result.IsSuccess 
                    ? Result<Organization>.Success(result.Value!) 
                    : Result<Organization>.Failure(result.Error);
            }
            catch (Exception ex)
            {
                return Result<Organization>.Failure($"Failed to create organization: {ex.Message}");
            }
        }

        public async Task<Result<Organization>> UpdateAsync(Organization organization, CancellationToken cancellationToken = default)
        {
            try
            {
                _context.Organizations.Update(organization);
                await _context.SaveChangesAsync(cancellationToken);

                // Reload with includes
                var result = await GetByIdAsync(organization.Id, cancellationToken);
                return result.IsSuccess 
                    ? Result<Organization>.Success(result.Value!) 
                    : Result<Organization>.Failure(result.Error);
            }
            catch (Exception ex)
            {
                return Result<Organization>.Failure($"Failed to update organization: {ex.Message}");
            }
        }

        public async Task<Result> DeleteAsync(Guid id, string deletedBy, CancellationToken cancellationToken = default)
        {
            try
            {
                var organization = await _context.Organizations
                    .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted, cancellationToken);

                if (organization == null)
                    return Result.Failure("Organization not found");

                organization.IsDeleted = true;
                organization.DeletedAt = DateTime.UtcNow;
                organization.DeletedBy = deletedBy;

                await _context.SaveChangesAsync(cancellationToken);
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure($"Failed to delete organization: {ex.Message}");
            }
        }

        // Organization search and pagination
        public async Task<Result<(IEnumerable<Organization> Organizations, int TotalCount)>> GetPaginatedAsync(
            int page, 
            int limit, 
            string? search = null, 
            OrganizationStatus? status = null,
            string? city = null,
            string? country = null,
            string? sortBy = null,
            string? sortOrder = "desc",
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _context.Organizations
                    .Include(o => o.Members)
                        .ThenInclude(m => m.User)
                    .Where(o => !o.IsDeleted);

                // Apply filters
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(o => o.Name.Contains(search) || 
                                           o.Description.Contains(search));
                }

                if (status.HasValue)
                {
                    query = query.Where(o => o.Status == status.Value);
                }

                if (!string.IsNullOrEmpty(city))
                {
                    query = query.Where(o => o.City != null && o.City.Contains(city));
                }

                if (!string.IsNullOrEmpty(country))
                {
                    query = query.Where(o => o.Country != null && o.Country.Contains(country));
                }

                // Apply sorting
                query = sortBy?.ToLower() switch
                {
                    "name" => sortOrder?.ToLower() == "asc" 
                        ? query.OrderBy(o => o.Name)
                        : query.OrderByDescending(o => o.Name),
                    "status" => sortOrder?.ToLower() == "asc" 
                        ? query.OrderBy(o => o.Status)
                        : query.OrderByDescending(o => o.Status),
                    "city" => sortOrder?.ToLower() == "asc" 
                        ? query.OrderBy(o => o.City)
                        : query.OrderByDescending(o => o.City),
                    _ => sortOrder?.ToLower() == "asc" 
                        ? query.OrderBy(o => o.CreatedAt)
                        : query.OrderByDescending(o => o.CreatedAt)
                };

                var totalCount = await query.CountAsync(cancellationToken);

                var organizations = await query
                    .Skip((page - 1) * limit)
                    .Take(limit)
                    .ToListAsync(cancellationToken);

                return Result<(IEnumerable<Organization>, int)>.Success((organizations, totalCount));
            }
            catch (Exception ex)
            {
                return Result<(IEnumerable<Organization>, int)>.Failure($"Failed to retrieve paginated organizations: {ex.Message}");
            }
        }

        // Organization member management
        public async Task<Result<IEnumerable<OrganizationMember>>> GetMembersAsync(Guid organizationId, CancellationToken cancellationToken = default)
        {
            try
            {
                var members = await _context.OrganizationMembers
                    .Include(m => m.User)
                    .Include(m => m.Organization)
                    .Where(m => !m.IsDeleted && m.OrganizationId == organizationId && m.IsActive)
                    .OrderBy(m => m.Role)
                    .ThenBy(m => m.JoinedAt)
                    .ToListAsync(cancellationToken);

                return Result<IEnumerable<OrganizationMember>>.Success(members);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<OrganizationMember>>.Failure($"Failed to retrieve organization members: {ex.Message}");
            }
        }

        public async Task<Result<OrganizationMember?>> GetMemberAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var member = await _context.OrganizationMembers
                    .Include(m => m.User)
                    .Include(m => m.Organization)
                    .Where(m => !m.IsDeleted)
                    .FirstOrDefaultAsync(m => m.OrganizationId == organizationId && m.UserId == userId, cancellationToken);

                return Result<OrganizationMember?>.Success(member);
            }
            catch (Exception ex)
            {
                return Result<OrganizationMember?>.Failure($"Failed to retrieve organization member: {ex.Message}");
            }
        }

        public async Task<Result<OrganizationMember>> AddMemberAsync(OrganizationMember member, CancellationToken cancellationToken = default)
        {
            try
            {
                await _context.OrganizationMembers.AddAsync(member, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                // Reload with includes
                var result = await GetMemberAsync(member.OrganizationId, member.UserId, cancellationToken);
                return result.IsSuccess 
                    ? Result<OrganizationMember>.Success(result.Value!) 
                    : Result<OrganizationMember>.Failure(result.Error);
            }
            catch (Exception ex)
            {
                return Result<OrganizationMember>.Failure($"Failed to add organization member: {ex.Message}");
            }
        }

        public async Task<Result<OrganizationMember>> UpdateMemberAsync(OrganizationMember member, CancellationToken cancellationToken = default)
        {
            try
            {
                _context.OrganizationMembers.Update(member);
                await _context.SaveChangesAsync(cancellationToken);

                // Reload with includes
                var result = await GetMemberAsync(member.OrganizationId, member.UserId, cancellationToken);
                return result.IsSuccess 
                    ? Result<OrganizationMember>.Success(result.Value!) 
                    : Result<OrganizationMember>.Failure(result.Error);
            }
            catch (Exception ex)
            {
                return Result<OrganizationMember>.Failure($"Failed to update organization member: {ex.Message}");
            }
        }

        public async Task<Result> RemoveMemberAsync(Guid organizationId, Guid userId, string removedBy, CancellationToken cancellationToken = default)
        {
            try
            {
                var member = await _context.OrganizationMembers
                    .FirstOrDefaultAsync(m => m.OrganizationId == organizationId && 
                                            m.UserId == userId && !m.IsDeleted, cancellationToken);

                if (member == null)
                    return Result.Failure("Organization member not found");

                member.IsDeleted = true;
                member.DeletedAt = DateTime.UtcNow;
                member.DeletedBy = removedBy;

                await _context.SaveChangesAsync(cancellationToken);
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure($"Failed to remove organization member: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<Organization>>> GetUserOrganizationsAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var organizations = await _context.OrganizationMembers
                    .Include(m => m.Organization)
                        .ThenInclude(o => o.Members)
                            .ThenInclude(m => m.User)
                    .Where(m => !m.IsDeleted && m.UserId == userId && m.IsActive)
                    .Select(m => m.Organization)
                    .Where(o => !o.IsDeleted)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToListAsync(cancellationToken);

                return Result<IEnumerable<Organization>>.Success(organizations);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<Organization>>.Failure($"Failed to retrieve user organizations: {ex.Message}");
            }
        }

        // Organization statistics
        public async Task<Result<int>> GetTotalCountAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var count = await _context.Organizations
                    .CountAsync(o => !o.IsDeleted, cancellationToken);
                return Result<int>.Success(count);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Failed to get total organization count: {ex.Message}");
            }
        }

        public async Task<Result<int>> GetActiveCountAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var count = await _context.Organizations
                    .CountAsync(o => !o.IsDeleted && o.Status == OrganizationStatus.Active, cancellationToken);
                return Result<int>.Success(count);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Failed to get active organization count: {ex.Message}");
            }
        }

        public async Task<Result<int>> GetPendingCountAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var count = await _context.Organizations
                    .CountAsync(o => !o.IsDeleted && o.Status == OrganizationStatus.PendingApproval, cancellationToken);
                return Result<int>.Success(count);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Failed to get pending organization count: {ex.Message}");
            }
        }

        // Validation helpers
        public async Task<Result<bool>> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var exists = await _context.Organizations
                    .AnyAsync(o => o.Id == id && !o.IsDeleted, cancellationToken);
                return Result<bool>.Success(exists);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to check organization existence: {ex.Message}");
            }
        }

        public async Task<Result<bool>> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _context.Organizations
                    .Where(o => !o.IsDeleted && o.Name.ToLower() == name.ToLower());

                if (excludeId.HasValue)
                {
                    query = query.Where(o => o.Id != excludeId.Value);
                }

                var exists = await query.AnyAsync(cancellationToken);
                return Result<bool>.Success(exists);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to check organization name existence: {ex.Message}");
            }
        }

        public async Task<Result<bool>> UserIsMemberAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var isMember = await _context.OrganizationMembers
                    .AnyAsync(m => !m.IsDeleted && 
                                 m.OrganizationId == organizationId && 
                                 m.UserId == userId && 
                                 m.IsActive, cancellationToken);
                return Result<bool>.Success(isMember);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to check organization membership: {ex.Message}");
            }
        }

        public async Task<Result<bool>> UserCanManageAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var canManage = await _context.OrganizationMembers
                    .AnyAsync(m => !m.IsDeleted && 
                                 m.OrganizationId == organizationId && 
                                 m.UserId == userId && 
                                 m.IsActive &&
                                 (m.Role == OrganizationMemberRole.Owner || m.Role == OrganizationMemberRole.Admin), cancellationToken);
                return Result<bool>.Success(canManage);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to check organization management permissions: {ex.Message}");
            }
        }

        // Authorization helpers (non-Result methods for authorization handlers)
        public async Task<bool> IsUserMemberAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _context.OrganizationMembers
                    .AnyAsync(m => !m.IsDeleted && 
                                 m.OrganizationId == organizationId && 
                                 m.UserId == userId && 
                                 m.IsActive, cancellationToken);
            }
            catch
            {
                // Return false on any exception for security reasons
                return false;
            }
        }

        public async Task<OrganizationMemberRole?> GetUserRoleAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var member = await _context.OrganizationMembers
                    .Where(m => !m.IsDeleted && 
                              m.OrganizationId == organizationId && 
                              m.UserId == userId && 
                              m.IsActive)
                    .FirstOrDefaultAsync(cancellationToken);

                return member?.Role;
            }
            catch
            {
                // Return null on any exception for security reasons
                return null;
            }
        }
    }
}