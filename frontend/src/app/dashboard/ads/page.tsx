'use client';

import Link from 'next/link';
import { useState } from 'react';
import { Button } from '@/components/ui/button';
import { useUserAds } from '@/hooks/use-ads';
import { UserAdGrid } from '@/components/ads/user-ad-grid';
import { transformToAdCardData } from '@/types/ad-card';

export default function UserAdsPage() {
  const { data: userAds, isLoading, error, isError, isFetching, fetchStatus } = useUserAds();
  const [filter, setFilter] = useState<'all' | 'draft' | 'pendingapproval' | 'approved'>('all');

  // Debug logging
  console.log('📊 Dashboard/Ads: useUserAds status:', { 
    isLoading,
    isError,
    isFetching,
    fetchStatus,
    hasData: !!userAds,
    dataLength: userAds?.length,
    error: error?.message
  });

  const transformedAds = userAds?.map(transformToAdCardData) || [];
  const filteredAds = filter === 'all' 
    ? transformedAds 
    : transformedAds.filter(ad => ad.status?.toLowerCase() === filter);

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-bold text-gray-900">My Ads</h1>
        <Button asChild>
          <Link href="/dashboard/ads/new">
            Create New Ad
          </Link>
        </Button>
      </div>

      {/* Filter Tabs */}
      <div className="border-b border-gray-200">
        <nav className="-mb-px flex space-x-8">
          {[
            { key: 'all', label: 'All Ads' },
            { key: 'draft', label: 'Drafts' },
            { key: 'pendingapproval', label: 'Pending' },
            { key: 'approved', label: 'Published' },
          ].map((tab) => (
            <button
              key={tab.key}
              onClick={() => setFilter(tab.key as typeof filter)}
              className={`whitespace-nowrap border-b-2 py-2 px-1 text-sm font-medium ${
                filter === tab.key
                  ? 'border-blue-500 text-blue-600'
                  : 'border-transparent text-gray-500 hover:border-gray-300 hover:text-gray-700'
              }`}
            >
              {tab.label}
            </button>
          ))}
        </nav>
      </div>

      {/* Ads Grid */}
      <UserAdGrid
        ads={filteredAds}
        isLoading={isLoading}
        error={error?.message || null}
        emptyMessage={`No ${filter === 'all' ? '' : filter} ads found. ${filter === 'all' ? 'Create your first ad!' : ''}`}
        showActions={true}
      />
    </div>
  );
}