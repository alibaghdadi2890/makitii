using Microsoft.EntityFrameworkCore;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Common.DTOs;
using Makitii.Application.Features.Users.DTOs;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;

namespace Makitii.Infrastructure.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant(), cancellationToken);
        }

        public async Task<User?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber, cancellationToken);
        }

        public async Task<User?> GetByKeycloakIdAsync(string keycloakId, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.KeycloakId == keycloakId, cancellationToken);
        }

        public async Task<User> CreateAsync(User user, CancellationToken cancellationToken = default)
        {
            user.Email = user.Email.ToLowerInvariant();
            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);
            return user;
        }

        public async Task<User> UpdateAsync(User user, CancellationToken cancellationToken = default)
        {
            user.Email = user.Email.ToLowerInvariant();
            _context.Users.Update(user);
            await _context.SaveChangesAsync(cancellationToken);
            return user;
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .AnyAsync(u => u.Id == id, cancellationToken);
        }

        public async Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Users
                .Where(u => u.Email == email.ToLowerInvariant());

            if (excludeId.HasValue)
            {
                query = query.Where(u => u.Id != excludeId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }

        public async Task<bool> PhoneNumberExistsAsync(string phoneNumber, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Users
                .Where(u => u.PhoneNumber == phoneNumber);

            if (excludeId.HasValue)
            {
                query = query.Where(u => u.Id != excludeId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }

        public async Task<bool> KeycloakIdExistsAsync(string keycloakId, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Users
                .Where(u => u.KeycloakId == keycloakId);

            if (excludeId.HasValue)
            {
                query = query.Where(u => u.Id != excludeId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }

        public async Task<IEnumerable<User>> GetUsersNeedingSyncAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .Where(u => u.IsActive && string.IsNullOrEmpty(u.KeycloakId))
                .ToListAsync(cancellationToken);
        }

        public async Task<PaginatedDto<User>> GetUsersForAdminAsync(AdminUserListRequest request, CancellationToken cancellationToken = default)
        {
            var queryable = _context.Users
                .IgnoreQueryFilters()
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                queryable = queryable.Where(u => 
                    u.Email.Contains(request.Search) || 
                    u.FirstName.Contains(request.Search) ||
                    u.LastName.Contains(request.Search) ||
                    u.PhoneNumber != null && u.PhoneNumber.Contains(request.Search));
            }

            if (request.IsActive.HasValue)
            {
                queryable = queryable.Where(u => u.IsActive == request.IsActive.Value);
            }

            if (request.Role.HasValue)
            {
                queryable = queryable.Where(u => u.Role == request.Role);
            }

            //if (!string.IsNullOrWhiteSpace(request.Country))
            //{
            //    queryable = queryable.Where(u => u.Country != null && u.Country.Contains(request.Country));
            //}

            //if (!string.IsNullOrWhiteSpace(request.City))
            //{
            //    queryable = queryable.Where(u => u.City != null && u.City.Contains(request.City));
            //}

            if (request.FromDate.HasValue)
            {
                queryable = queryable.Where(u => u.CreatedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                queryable = queryable.Where(u => u.CreatedAt <= request.ToDate.Value.AddDays(1));
            }

            // Apply sorting
            queryable = request.SortBy?.ToLower() switch
            {
                "email" => request.SortOrder?.ToLower() == "asc" ? 
                    queryable.OrderBy(u => u.Email) : 
                    queryable.OrderByDescending(u => u.Email),
                "name" => request.SortOrder?.ToLower() == "asc" ? 
                    queryable.OrderBy(u => u.FirstName).ThenBy(u => u.LastName) : 
                    queryable.OrderByDescending(u => u.FirstName).ThenByDescending(u => u.LastName),
                "role" => request.SortOrder?.ToLower() == "asc" ? 
                    queryable.OrderBy(u => u.Role) : 
                    queryable.OrderByDescending(u => u.Role),
                "status" => request.SortOrder?.ToLower() == "asc" ? 
                    queryable.OrderBy(u => u.IsActive) : 
                    queryable.OrderByDescending(u => u.IsActive),
                "lastlogin" => request.SortOrder?.ToLower() == "asc" ? 
                    queryable.OrderBy(u => u.LastLoginAt) : 
                    queryable.OrderByDescending(u => u.LastLoginAt),
                "created" => request.SortOrder?.ToLower() == "asc" ? 
                    queryable.OrderBy(u => u.CreatedAt) : 
                    queryable.OrderByDescending(u => u.CreatedAt),
                _ => queryable.OrderByDescending(u => u.CreatedAt)
            };

            var totalCount = await queryable.CountAsync(cancellationToken);
            var skip = (request.Page - 1) * request.Limit;
            var users = await queryable
                .Skip(skip)
                .Take(request.Limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)Math.Ceiling((double)totalCount / request.Limit);

            return new PaginatedDto<User>
            {
                Data = users,
                TotalCount = totalCount,
                PageNumber = request.Page,
                PageSize = request.Limit,
                TotalPages = totalPages
            };
        }

        public async Task<User?> GetUserForAdminAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var user = await _context.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
                
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<int> GetUserCountByStatusAsync(bool isActive, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .IgnoreQueryFilters()
                .CountAsync(u => u.IsActive == isActive, cancellationToken);
        }

        public async Task<int> GetUserCountCreatedBetweenAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .IgnoreQueryFilters()
                .CountAsync(u => u.CreatedAt >= startDate && u.CreatedAt < endDate, cancellationToken);
        }

        public async Task<int> GetUsersWithAdsCountAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .IgnoreQueryFilters()
                .Where(u => _context.Ads.Any(a => a.UserId == u.Id))
                .CountAsync(cancellationToken);
        }

        public async Task<int> GetUsersWithoutAdsCountAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .IgnoreQueryFilters()
                .Where(u => !_context.Ads.Any(a => a.UserId == u.Id))
                .CountAsync(cancellationToken);
        }

        public async Task<Dictionary<UserRole, int>> GetUserCountByRoleAsync(CancellationToken cancellationToken = default)
        {
            var counts = await _context.Users
                .IgnoreQueryFilters()
                .GroupBy(u => u.Role)
                .Select(g => new { Role = g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken);

            return counts.ToDictionary(x => x.Role, x => x.Count);
        }

        public async Task<Dictionary<string, int>> GetUserCountByCountryAsync(CancellationToken cancellationToken = default)
        {
            var counts = await _context.Users
                .IgnoreQueryFilters()
                .Where(u => u.Country != null)
                .GroupBy(u => u.Country)
                .Select(g => new { Country = g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken);

            return counts.ToDictionary(x => x.Country!, x => x.Count);
        }

    }
}