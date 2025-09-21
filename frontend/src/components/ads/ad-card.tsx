import Link from 'next/link';
import Image from 'next/image';
import { Building2, Shield } from 'lucide-react';
import { Card, CardContent } from '@/components/ui/card';
import { formatCurrency, formatRelativeTime } from '@/utils/format';
import { getThumbnailUrl, getImageUrl } from '@/utils/image';
import { ROUTES } from '@/config';
import type { AdCardData } from '@/types/ad-card';

interface AdCardProps {
  ad: AdCardData;
}

export function AdCard({ ad }: AdCardProps) {
  const primaryImage = ad.images?.find(img => img.isPrimary) || ad.images?.[0];
  const imageUrl = primaryImage ? getThumbnailUrl(primaryImage.imageUrl, primaryImage.thumbnailUrl) : null;

  return (
    <Link href={ROUTES.AD_DETAILS(ad.slug)}>
      <Card className="overflow-hidden hover:shadow-md transition-shadow cursor-pointer">
        <div className="aspect-[4/3] relative">
          {imageUrl ? (
            <Image
              src={imageUrl}
              alt={ad.title}
              fill
              className="object-cover"
              sizes="(max-width: 768px) 100vw, (max-width: 1200px) 50vw, 33vw"
            />
          ) : (
            <div className="w-full h-full bg-gray-200 flex items-center justify-center">
              <div className="text-gray-400 text-center">
                <svg
                  className="mx-auto h-12 w-12 text-gray-300"
                  fill="none"
                  viewBox="0 0 24 24"
                  stroke="currentColor"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth={2}
                    d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L20 14m-6-6h.01M6 20h12a2 2 0 002-2V6a2 2 0 00-2-2H6a2 2 0 00-2 2v12a2 2 0 002 2z"
                  />
                </svg>
                <p className="mt-2 text-sm">No Image</p>
              </div>
            </div>
          )}
          {ad.isFeatured && (
            <div className="absolute top-2 right-2 bg-yellow-500 text-white px-2 py-1 rounded text-xs font-medium">
              Featured
            </div>
          )}
        </div>
        
        <CardContent className="p-4">
          <h3 className="font-semibold text-gray-900 line-clamp-2 mb-2">
            {ad.title}
          </h3>
          
          {ad.price && (
            <div className="text-lg font-bold text-blue-600 mb-2">
              {formatCurrency(ad.price, ad.currency)}
            </div>
          )}
          
          {ad.organization && (
            <div className="flex items-center space-x-2 mb-2">
              <div className="flex-shrink-0 w-4 h-4">
                {ad.organization.logoUrl ? (
                  <Image
                    src={getImageUrl(ad.organization.logoUrl) || ad.organization.logoUrl}
                    alt={`${ad.organization.name} logo`}
                    width={16}
                    height={16}
                    className="w-full h-full object-contain rounded-sm"
                  />
                ) : (
                  <Building2 className="w-4 h-4 text-blue-500" />
                )}
              </div>
              <div className="flex items-center space-x-1 min-w-0 flex-1">
                <span className="text-sm text-blue-600 font-medium truncate">
                  {ad.organization.name}
                </span>
                {ad.organization.isVerified && (
                  <Shield className="w-3 h-3 text-blue-500 flex-shrink-0" title="Verified Organization" />
                )}
              </div>
            </div>
          )}
          
          <div className="flex items-center justify-between text-sm text-gray-500">
            <span>{ad.categoryName}</span>
            <span>{formatRelativeTime(ad.createdAt)}</span>
          </div>
          
          {(ad.city || ad.country) && (
            <div className="text-sm text-gray-500 mt-1">
              {[ad.city, ad.country].filter(Boolean).join(', ')}
            </div>
          )}
        </CardContent>
      </Card>
    </Link>
  );
}