using Makitii.Application.Common.DTOs;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Ads.DTOs;
using Makitii.Domain.Common;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;

namespace Makitii.Infrastructure.Data.Repositories
{
    public class AdRepository : IAdRepository
    {
        private readonly ApplicationDbContext _context;

        public AdRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Ad?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Ads
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        }

        public async Task<Ad?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Ads
                .Include(a => a.Category)
                .Include(a => a.User)
                .Include(a => a.Organization)
                .Include(a => a.Properties)
                    .ThenInclude(p => p.CategoryProperty)
                .Include(a => a.Images)
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        }

        public async Task<Ad?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
        {
            return await _context.Ads
                .Include(a => a.Category)
                .Include(a => a.User)
                .Include(a => a.Organization)
                .Include(a => a.Properties)
                    .ThenInclude(p => p.CategoryProperty)
                .Include(a => a.Images)
                .FirstOrDefaultAsync(a => a.Slug == slug, cancellationToken);
        }

        public async Task<Ad> CreateAsync(Ad ad, CancellationToken cancellationToken = default)
        {
            _context.Ads.Add(ad);
            await _context.SaveChangesAsync(cancellationToken);
            return ad;
        }

        public async Task<Ad> UpdateAsync(Ad ad, CancellationToken cancellationToken = default)
        {
            _context.Ads.Update(ad);
            await _context.SaveChangesAsync(cancellationToken);
            return ad;
        }

        public async Task UpdateAdViewsCountAsync(Guid adId,  int count, CancellationToken cancellationToken = default)
        {
            await _context.Ads.Where(x => x.Id ==  adId)
                .ExecuteUpdateAsync(setters =>  setters.SetProperty(c => c.ViewsCount, count), cancellationToken);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var ad = await _context.Ads
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

            if (ad != null)
            {
                _context.Ads.Remove(ad); // This will trigger soft delete via SaveChanges override
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Ads
                .AnyAsync(a => a.Id == id, cancellationToken);
        }

        public async Task<bool> SlugExistsAsync(string slug, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Ads
                .Where(a => a.Slug == slug);

            if (excludeId.HasValue)
            {
                query = query.Where(a => a.Id != excludeId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }

        public async Task<IEnumerable<Ad>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.Ads
                .Include(a => a.Category)
                .Include(a => a.Properties)
                    .ThenInclude(p => p.CategoryProperty)
                .Include(a => a.Images)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Ad>> GetByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken = default)
        {
            return await _context.Ads
                .Include(a => a.Category)
                .Include(a => a.User)
                .Include(a => a.Properties)
                    .ThenInclude(p => p.CategoryProperty)
                .Include(a => a.Images)
                .Where(a => a.CategoryId == categoryId && a.Status == AdStatus.Approved)
                .OrderByDescending(a => a.IsFeatured)
                .ThenByDescending(a => a.IsUrgent)
                .ThenByDescending(a => a.PublishedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Ad>> GetActiveAdsAsync(int skip = 0, int take = 50, CancellationToken cancellationToken = default)
        {
            return await _context.Ads
                .Include(a => a.Category)
                .Include(a => a.User)
                .Include(a => a.Properties)
                    .ThenInclude(p => p.CategoryProperty)
                .Include(a => a.Images)
                .Where(a => a.Status == AdStatus.Approved && (a.ExpiresAt == null || a.ExpiresAt.Value.Date >= DateTime.UtcNow.Date))
                .OrderByDescending(a => a.IsFeatured)
                .ThenByDescending(a => a.IsUrgent)
                .ThenByDescending(a => a.PublishedAt)
                .Skip(skip)
                .Take(take)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Ad>> GetAllActiveAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Ads
                .Include(a => a.Category)
                .Include(a => a.User)
                .Where(a => a.Status == AdStatus.Approved && (a.ExpiresAt == null || a.ExpiresAt.Value.Date >= DateTime.UtcNow.Date))
                .ToListAsync(cancellationToken);
        }

        public async Task<PaginatedDto<Ad>> GetPaginatedAsync(
            string? query = null,
            Guid? categoryId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string? city = null,
            string? country = null,
            int page = 1,
            int limit = 12,
            string? sortBy = null,
            string? sortOrder = "desc",
            CancellationToken cancellationToken = default)
        {
            var today = DateTime.Today.ToUniversalTime();
            var queryable = _context.Ads
                .Include(a => a.Category)
                .Include(a => a.User)
                .Include(a => a.Properties)
                    .ThenInclude(p => p.CategoryProperty)
                .Include(a => a.Images)
                .Where(a => a.Status == AdStatus.Approved && (a.ExpiresAt == null || a.ExpiresAt.Value.Date >= today));

            // Apply filters
            if (!string.IsNullOrWhiteSpace(query))
            {
                queryable = queryable.Where(a =>
                    a.Title.Contains(query) ||
                    a.Description.Contains(query));
            }

            if (categoryId.HasValue)
            {
                queryable = queryable.Where(a => a.CategoryId == categoryId.Value);
            }

            if (minPrice.HasValue)
            {
                queryable = queryable.Where(a => a.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                queryable = queryable.Where(a => a.Price <= maxPrice.Value);
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                queryable = queryable.Where(a => a.User.City != null && a.User.City.Contains(city));
            }

            if (!string.IsNullOrWhiteSpace(country))
            {
                queryable = queryable.Where(a => a.User.Country != null && a.User.Country.Contains(country));
            }

            // Apply sorting
            queryable = sortBy?.ToLower() switch
            {
                "price" => sortOrder?.ToLower() == "asc" ?
                    queryable.OrderBy(a => a.Price) :
                    queryable.OrderByDescending(a => a.Price),
                "title" => sortOrder?.ToLower() == "asc" ?
                    queryable.OrderBy(a => a.Title) :
                    queryable.OrderByDescending(a => a.Title),
                "created" => sortOrder?.ToLower() == "asc" ?
                    queryable.OrderBy(a => a.CreatedAt) :
                    queryable.OrderByDescending(a => a.CreatedAt),
                _ => queryable
                    .OrderByDescending(a => a.IsFeatured)
                    .ThenByDescending(a => a.IsUrgent)
                    .ThenByDescending(a => a.PublishedAt)
            };

            // Get total count
            var totalCount = await queryable.CountAsync(cancellationToken);

            // Apply pagination
            var skip = (page - 1) * limit;
            var ads = await queryable
                .Skip(skip)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)Math.Ceiling((double)totalCount / limit);

            return new PaginatedDto<Ad>
            {
                Data = ads,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = limit,
                TotalPages = totalPages
            };
        }

        public async Task<bool> UserOwnsAdAsync(Guid adId, Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.Ads
                .AnyAsync(a => a.Id == adId && a.UserId == userId, cancellationToken);
        }

        public async Task<PaginatedDto<Ad>> GetAdsForAdminAsync(AdminAdListRequest request, CancellationToken cancellationToken = default)
        {
            var queryable = _context.Ads
                .IgnoreQueryFilters()
                .Include(a => a.Category)
                .Include(a => a.User)
                .Include(a => a.Properties)
                    .ThenInclude(p => p.CategoryProperty)
                .Include(a => a.Images)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                queryable = queryable.Where(a =>
                    a.Title.Contains(request.Search) ||
                    a.Description.Contains(request.Search) ||
                    a.User.Email.Contains(request.Search) ||
                    a.User.FirstName.Contains(request.Search) ||
                    a.User.LastName.Contains(request.Search));
            }

            if (request.Status.HasValue)
            {
                queryable = queryable.Where(a => a.Status == request.Status.Value);
            }

            if (request.CategoryId.HasValue)
            {
                queryable = queryable.Where(a => a.CategoryId == request.CategoryId.Value);
            }

            if (request.UserId.HasValue)
            {
                queryable = queryable.Where(a => a.UserId == request.UserId.Value);
            }

            //if (request.IsFeatured.HasValue)
            //{
            //    queryable = queryable.Where(a => a.IsFeatured == request.IsFeatured.Value);
            //}

            //if (request.IsUrgent.HasValue)
            //{
            //    queryable = queryable.Where(a => a.IsUrgent == request.IsUrgent.Value);
            //}

            //if (request.DateFrom.HasValue)
            //{
            //    queryable = queryable.Where(a => a.CreatedAt >= request.DateFrom.Value);
            //}

            //if (request.DateTo.HasValue)
            //{
            //    queryable = queryable.Where(a => a.CreatedAt <= request.DateTo.Value.AddDays(1));
            //}

            // Apply sorting
            queryable = request.SortBy?.ToLower() switch
            {
                "title" => request.SortOrder?.ToLower() == "asc" ?
                    queryable.OrderBy(a => a.Title) :
                    queryable.OrderByDescending(a => a.Title),
                "price" => request.SortOrder?.ToLower() == "asc" ?
                    queryable.OrderBy(a => a.Price) :
                    queryable.OrderByDescending(a => a.Price),
                "status" => request.SortOrder?.ToLower() == "asc" ?
                    queryable.OrderBy(a => a.Status) :
                    queryable.OrderByDescending(a => a.Status),
                "user" => request.SortOrder?.ToLower() == "asc" ?
                    queryable.OrderBy(a => a.User.FullName) :
                    queryable.OrderByDescending(a => a.User.FullName),
                "created" => request.SortOrder?.ToLower() == "asc" ?
                    queryable.OrderBy(a => a.CreatedAt) :
                    queryable.OrderByDescending(a => a.CreatedAt),
                _ => queryable.OrderByDescending(a => a.CreatedAt)
            };

            var totalCount = await queryable.CountAsync(cancellationToken);
            var skip = (request.Page - 1) * request.Limit;
            var ads = await queryable
                .Skip(skip)
                .Take(request.Limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)Math.Ceiling((double)totalCount / request.Limit);

            return new PaginatedDto<Ad>
            {
                Data = ads,
                TotalCount = totalCount,
                PageNumber = request.Page,
                PageSize = request.Limit,
                TotalPages = totalPages
            };
        }

        public async Task<Ad?> GetAdForAdminAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Ads
                .IgnoreQueryFilters()
                .Include(a => a.Category)
                .Include(a => a.User)
                .Include(a => a.Properties)
                    .ThenInclude(p => p.CategoryProperty)
                .Include(a => a.Images)
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<Ad>> GetAdsByUserIdForAdminAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.Ads
                .IgnoreQueryFilters()
                .Include(a => a.Category)
                .Include(a => a.Properties)
                    .ThenInclude(p => p.CategoryProperty)
                .Include(a => a.Images)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<Dictionary<AdStatus, int>> GetAdCountByStatusAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Ads
                .GroupBy(ad => ad.Status)
                .ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
        }

        public async Task<int> GetAdCountCreatedBetweenAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
        {
            //DateTime fromDate = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
            //DateTime toDate = DateTime.SpecifyKind(endDate, DateTimeKind.Utc);
            return await _context.Ads
                .IgnoreQueryFilters()
                .CountAsync(cancellationToken);
                //.CountAsync(a => a.CreatedAt >= fromDate && a.CreatedAt < toDate, cancellationToken);
        }

        public async Task<decimal> GetTotalAdValueAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Ads
                .IgnoreQueryFilters()
                .Where(a => a.Status == AdStatus.Approved && a.Price.HasValue)
                .SumAsync(a => a.Price!.Value, cancellationToken);
        }

        public async Task<decimal> GetAverageAdPriceAsync(CancellationToken cancellationToken = default)
        {
            var ads = await _context.Ads
                .IgnoreQueryFilters()
                .Where(a => a.Status == AdStatus.Approved && a.Price.HasValue && a.Price > 0)
                .Select(a => a.Price!.Value)
                .ToListAsync(cancellationToken);

            return ads.Any() ? ads.Average() : 0;
        }

        public async Task<(IEnumerable<Ad> Ads, int TotalCount)> GetByOrganizationIdAsync(Guid organizationId, int page = 1, int limit = 12, CancellationToken cancellationToken = default)
        {
            var query = _context.Ads
                .Include(a => a.Category)
                .Include(a => a.User)
                .Include(a => a.Organization)
                .Include(a => a.Properties)
                    .ThenInclude(p => p.CategoryProperty)
                .Include(a => a.Images)
                .Where(a => a.OrganizationId == organizationId && a.Status == AdStatus.Approved)
                .OrderByDescending(a => a.PublishedAt ?? a.CreatedAt);

            var totalCount = await query.CountAsync(cancellationToken);
            
            var ads = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            return (ads, totalCount);
        }

    }
}