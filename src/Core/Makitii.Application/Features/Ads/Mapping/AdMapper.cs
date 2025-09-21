using Makitii.Application.Features.Ads.DTOs;
using Makitii.Application.Features.Users.DTOs;
using Makitii.Application.Features.Users.Mapping;
using Makitii.Domain.Entities;
using Makitii.Domain.Enums;
using System.Text;

namespace Makitii.Application.Features.Ads.Mapping
{
    public static class AdMapper
    {
        public static AdDto ToDto(this Ad ad)
        {
            return new AdDto
            {
                Id = ad.Id,
                Title = ad.Title,
                Description = ad.Description,
                Price = ad.Price,
                Currency = ad.Currency,
                IsPriceNegotiable = ad.IsPriceNegotiable,
                Status = ad.Status,
                PublishedAt = ad.PublishedAt,
                ExpiresAt = ad.ExpiresAt,
                ViewsCount = ad.ViewsCount,
                ContactPhone = ad.ContactPhone,
                ContactEmail = ad.ContactEmail,
                Location = ad.Location,
                City = ad.City,
                Country = ad.Country,
                Latitude = ad.Latitude,
                Longitude = ad.Longitude,
                IsFeatured = ad.IsFeatured,
                FeaturedUntil = ad.FeaturedUntil,
                IsUrgent = ad.IsUrgent,
                UrgentUntil = ad.UrgentUntil,
                Tags = ad.GetTagsList(),
                Slug = ad.Slug,
                UserId = ad.UserId,
                CategoryId = ad.CategoryId,
                CategoryName = ad.Category?.Name ?? string.Empty,
                UserName = ad.User?.FullName ?? string.Empty,
                User = ad.User != null ? new AdUserDto
                {
                    FullName = ad.User.FullName ?? string.Empty,
                    City = ad.User.City,
                    Country = ad.User.Country
                } : new AdUserDto(),
                CreatedAt = ad.CreatedAt,
                UpdatedAt = ad.UpdatedAt ?? DateTime.UtcNow,
                Properties = ad.Properties?.Select(p => p.ToDto()).ToList() ?? new List<AdPropertyDto>(),
                Images = ad.Images?.Select(i => i.ToDto()).ToList() ?? new List<AdImageDto>(),
                
                // Organization information
                OrganizationId = ad.OrganizationId,
                Organization = ad.Organization != null ? new AdOrganizationDto
                {
                    Id = ad.Organization.Id,
                    Name = ad.Organization.Name,
                    LogoUrl = ad.Organization.LogoUrl,
                    Website = ad.Organization.Website,
                    ContactPhone = ad.Organization.ContactPhone,
                    City = ad.Organization.City,
                    Country = ad.Organization.Country,
                    IsVerified = ad.Organization.IsActive
                } : null
            };
        }

        public static Ad ToEntity(this CreateAdRequest request, Guid userId, AdStatus status)
        {
            return new Ad
            {
                Id = Guid.NewGuid(),
                Title = request.Title.Trim(),
                Description = request.Description.Trim(),
                Price = request.Price,
                Currency = string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency.ToUpperInvariant(),
                IsPriceNegotiable = request.IsPriceNegotiable,
                ContactPhone = string.IsNullOrWhiteSpace(request.ContactPhone) ? null : request.ContactPhone.Trim(),
                ContactEmail = string.IsNullOrWhiteSpace(request.ContactEmail) ? null : request.ContactEmail.Trim().ToLowerInvariant(),
                Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim(),
                City = string.IsNullOrWhiteSpace(request.City) ? null : request.City.Trim(),
                Country = string.IsNullOrWhiteSpace(request.Country) ? null : request.Country.Trim(),
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Tags = string.IsNullOrWhiteSpace(request.Tags) ? null : request.Tags.Trim(),
                Slug = GenerateSlug(request.Title),
                UserId = userId,
                CategoryId = request.CategoryId,
                OrganizationId = request.OrganizationId, // Support for organization ads
                ExpiresAt = request.ExpiresAt,
                Status = status,
                ViewsCount = 0,
                IsFeatured = false,
                IsUrgent = false
            };
        }

        public static void UpdateFromRequest(this Ad ad, UpdateAdRequest request)
        {
            ad.Title = request.Title.Trim();
            ad.Description = request.Description.Trim();
            ad.Price = request.Price;
            ad.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency.ToUpperInvariant();
            ad.IsPriceNegotiable = request.IsPriceNegotiable;
            ad.ContactPhone = string.IsNullOrWhiteSpace(request.ContactPhone) ? null : request.ContactPhone.Trim();
            ad.ContactEmail = string.IsNullOrWhiteSpace(request.ContactEmail) ? null : request.ContactEmail.Trim().ToLowerInvariant();
            ad.Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim();
            ad.City = string.IsNullOrWhiteSpace(request.City) ? null : request.City.Trim();
            ad.Country = string.IsNullOrWhiteSpace(request.Country) ? null : request.Country.Trim();
            ad.Latitude = request.Latitude;
            ad.Longitude = request.Longitude;
            ad.Tags = string.IsNullOrWhiteSpace(request.Tags) ? null : request.Tags.Trim();
            ad.ExpiresAt = request.ExpiresAt;
            ad.Slug = GenerateSlug(request.Title);
        }

        public static AdPropertyDto ToDto(this AdProperty property)
        {
            return new AdPropertyDto
            {
                Id = property.Id,
                CategoryPropertyId = property.CategoryPropertyId,
                Value = property.Value,
                PropertyName = property.CategoryProperty?.Name ?? string.Empty,
                DisplayName = property.CategoryProperty?.DisplayName ?? string.Empty,
                PropertyType = property.CategoryProperty?.PropertyType ?? Domain.Enums.CategoryPropertyType.Text
            };
        }

        public static AdProperty ToEntity(this AdPropertyRequest request, Guid adId)
        {
            return new AdProperty
            {
                Id = Guid.NewGuid(),
                AdId = adId,
                CategoryPropertyId = request.CategoryPropertyId,
                Value = request.Value?.Trim() ?? string.Empty
            };
        }

        public static AdImage ToEntity(this AdImageRequest request, Guid adId, string imageUrl, string? thumbnailUrl = null)
        {
            return new AdImage
            {
                Id = Guid.NewGuid(),
                AdId = adId,
                FileName = request.FileName,
                OriginalFileName = request.FileName,
                ImageUrl = imageUrl,
                ThumbnailUrl = thumbnailUrl,
                FileSize = request.FileSize,
                ContentType = request.ContentType,
                DisplayOrder = request.DisplayOrder,
                IsPrimary = request.IsPrimary,
                AltText = string.IsNullOrWhiteSpace(request.AltText) ? null : request.AltText.Trim()
            };
        }

        public static AdImage ToEntity(this AdImageMetadataRequest request, Guid adId, string imageUrl, string? thumbnailUrl = null)
        {
            return new AdImage
            {
                Id = Guid.NewGuid(),
                AdId = adId,
                FileName = Path.GetFileName(imageUrl),
                OriginalFileName = Path.GetFileName(imageUrl),
                ImageUrl = imageUrl,
                ThumbnailUrl = thumbnailUrl,
                DisplayOrder = request.DisplayOrder,
                IsPrimary = request.IsPrimary,
                AltText = string.IsNullOrWhiteSpace(request.AltText) ? null : request.AltText.Trim()
            };
        }

        public static AdImageDto ToDto(this AdImage image)
        {
            return new AdImageDto
            {
                Id = image.Id,
                FileName = image.FileName,
                ImageUrl = image.ImageUrl,
                ThumbnailUrl = image.ThumbnailUrl,
                IsPrimary = image.IsPrimary,
                DisplayOrder = image.DisplayOrder,
                AltText = image.AltText
            };
        }

        private static string GenerateSlug(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return Guid.NewGuid().ToString()[..8];

            // Convert to lowercase and replace spaces and special characters with hyphens
            var slug = title.ToLowerInvariant()
                           .Replace(" ", "-")
                           .Replace("_", "-");

            // Remove special characters except hyphens and alphanumeric
            var sb = new StringBuilder();
            foreach (char c in slug)
            {
                if (char.IsLetterOrDigit(c) || c == '-')
                    sb.Append(c);
            }

            slug = sb.ToString();

            // Remove multiple consecutive hyphens
            while (slug.Contains("--"))
                slug = slug.Replace("--", "-");

            // Remove leading and trailing hyphens
            slug = slug.Trim('-');

            // Limit length and ensure it's not empty
            if (string.IsNullOrEmpty(slug))
                slug = Guid.NewGuid().ToString()[..8];
            else if (slug.Length > 100)
                slug = slug[..100].TrimEnd('-');

            // Add timestamp to make it more unique
            return $"{slug}-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
        }

        public static AdminAdDto ToAdminDto(this Ad ad)
        {
            return new AdminAdDto
            {
                Id = ad.Id,
                Title = ad.Title,
                Description = ad.Description,
                Price = ad.Price,
                Currency = ad.Currency,
                IsPriceNegotiable = ad.IsPriceNegotiable,
                Status = ad.Status,
                PublishedAt = ad.PublishedAt,
                ExpiresAt = ad.ExpiresAt,
                ViewsCount = ad.ViewsCount,
                ContactPhone = ad.ContactPhone,
                ContactEmail = ad.ContactEmail,
                Location = ad.Location,
                City = ad.City,
                Country = ad.Country,
                Latitude = ad.Latitude,
                Longitude = ad.Longitude,
                IsFeatured = ad.IsFeatured,
                FeaturedUntil = ad.FeaturedUntil,
                IsUrgent = ad.IsUrgent,
                UrgentUntil = ad.UrgentUntil,
                Tags = ad.GetTagsList(),
                Slug = ad.Slug,
                UserId = ad.UserId,
                CategoryId = ad.CategoryId,
                CategoryName = ad.Category?.Name ?? string.Empty,
                UserName = ad.User?.FullName ?? string.Empty,
                CreatedAt = ad.CreatedAt,
                UpdatedAt = ad.UpdatedAt ?? DateTime.UtcNow,
                Properties = ad.Properties?.Select(p => p.ToDto()).ToList() ?? new List<AdPropertyDto>(),
                Images = ad.Images?.Select(i => i.ToDto()).ToList() ?? new List<AdImageDto>(),
                
                // Organization information
                OrganizationId = ad.OrganizationId,
                Organization = ad.Organization != null ? new AdOrganizationDto
                {
                    Id = ad.Organization.Id,
                    Name = ad.Organization.Name,
                    LogoUrl = ad.Organization.LogoUrl,
                    Website = ad.Organization.Website,
                    ContactPhone = ad.Organization.ContactPhone,
                    City = ad.Organization.City,
                    Country = ad.Organization.Country,
                    IsVerified = ad.Organization.IsActive
                } : null,
                
                // Admin-specific fields
                User = ad.User?.ToDto() ?? new UserProfileDto(),
                RejectionReason = ad.RejectionReason,
                RejectedAt = ad.RejectedAt,
                RejectedBy = ad.RejectedBy,
                ApprovedAt = ad.ApprovedAt,
                ApprovedBy = ad.ApprovedBy
            };
        }
    }
}