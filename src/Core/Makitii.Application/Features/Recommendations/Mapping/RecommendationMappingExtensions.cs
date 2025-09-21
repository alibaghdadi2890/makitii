using Makitii.Application.Features.Ads.DTOs;
using Makitii.Application.Features.Ads.Mapping;
using Makitii.Domain.Entities;

namespace Makitii.Application.Features.Recommendations.Mapping
{
    public static class RecommendationMappingExtensions
    {
        public static AdDto ToAdDto(this Ad ad)
        {
            return ad.ToDto(); // Use existing mapping from Ads feature
        }
    }
}