'use client';

import Link from 'next/link';
import Image from 'next/image';
import { useState } from 'react';
import { Card, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { formatCurrency, formatRelativeTime } from '@/utils/format';
import { getThumbnailUrl } from '@/utils/image';
import { ROUTES } from '@/config';
import { usePublishAd, useDeleteAd } from '@/hooks/use-ads';
import type { AdCardData } from '@/types/ad-card';

interface UserAdCardProps {
  ad: AdCardData;
  showActions?: boolean;
}

export function UserAdCard({ ad, showActions = true }: UserAdCardProps) {
  const [isDeleting, setIsDeleting] = useState(false);
  const primaryImage = ad.images?.find(img => img.isPrimary) || ad.images?.[0];
  const imageUrl = primaryImage ? getThumbnailUrl(primaryImage.imageUrl, primaryImage.thumbnailUrl) : null;
  
  const publishMutation = usePublishAd();
  const deleteMutation = useDeleteAd();

  const handlePublish = async (e: React.MouseEvent) => {
    e.preventDefault();
    e.stopPropagation();
    
    if (confirm('Are you sure you want to publish this ad?')) {
      try {
        await publishMutation.mutateAsync(ad.id);
      } catch (error) {
        console.error('Failed to publish ad:', error);
        alert('Failed to publish ad. Please try again.');
      }
    }
  };

  const handleDelete = async (e: React.MouseEvent) => {
    e.preventDefault();
    e.stopPropagation();
    
    if (confirm('Are you sure you want to delete this ad? This action cannot be undone.')) {
      setIsDeleting(true);
      try {
        await deleteMutation.mutateAsync(ad.id);
      } catch (error) {
        console.error('Failed to delete ad:', error);
        alert('Failed to delete ad. Please try again.');
        setIsDeleting(false);
      }
    }
  };

  const getStatusBadge = () => {
    if (!ad.status) return null;
    
    const statusColors = {
      draft: 'bg-gray-100 text-gray-800',
      pending: 'bg-yellow-100 text-yellow-800', 
      approved: 'bg-green-100 text-green-800',
      rejected: 'bg-red-100 text-red-800',
      expired: 'bg-gray-100 text-gray-600'
    };
    
    const colorClass = statusColors[ad.status.toLowerCase() as keyof typeof statusColors] || 'bg-gray-100 text-gray-800';
    
    return (
      <div className={`absolute top-2 left-2 px-2 py-1 rounded text-xs font-medium ${colorClass}`}>
        {ad.status}
      </div>
    );
  };

  return (
    <Card className="overflow-hidden hover:shadow-md transition-shadow">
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
        
        {getStatusBadge()}
        
        {ad.isFeatured && (
          <div className="absolute top-2 right-2 bg-yellow-500 text-white px-2 py-1 rounded text-xs font-medium">
            Featured
          </div>
        )}
      </div>
      
      <CardContent className="p-4">
        <Link href={ROUTES.AD_DETAILS(ad.slug)} className="block hover:text-blue-600">
          <h3 className="font-semibold text-gray-900 line-clamp-2 mb-2">
            {ad.title}
          </h3>
        </Link>
        
        {ad.price && (
          <div className="text-lg font-bold text-blue-600 mb-2">
            {formatCurrency(ad.price, ad.currency)}
          </div>
        )}
        
        <div className="flex items-center justify-between text-sm text-gray-500 mb-2">
          <span>{ad.categoryName}</span>
          <span>{formatRelativeTime(ad.createdAt)}</span>
        </div>
        
        {(ad.city || ad.country) && (
          <div className="text-sm text-gray-500 mb-3">
            {[ad.city, ad.country].filter(Boolean).join(', ')}
          </div>
        )}

        {showActions && (
          <div className="flex gap-2 mt-3">
            <Button 
              size="sm" 
              variant="outline" 
              asChild
              className="flex-1"
            >
              <Link href={`/dashboard/ads/${ad.id}/edit`}>
                Edit
              </Link>
            </Button>
            
            {ad.status?.toLowerCase() === 'draft' && (
              <Button 
                size="sm" 
                onClick={handlePublish}
                disabled={publishMutation.isPending}
                className="flex-1"
              >
                {publishMutation.isPending ? 'Publishing...' : 'Publish'}
              </Button>
            )}
            
            <Button 
              size="sm" 
              variant="destructive" 
              onClick={handleDelete}
              disabled={isDeleting || deleteMutation.isPending}
              className="flex-1"
            >
              {isDeleting || deleteMutation.isPending ? 'Deleting...' : 'Delete'}
            </Button>
          </div>
        )}
      </CardContent>
    </Card>
  );
}