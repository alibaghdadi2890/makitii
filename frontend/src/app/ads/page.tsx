'use client';

import { useState } from 'react';
import { useSearchParams } from 'next/navigation';
import { MainLayout } from '@/components/layout/main-layout';
import { AdGrid } from '@/components/ads/ad-grid';
import { SearchFilters } from '@/components/ads/search-filters';
import { SavedSearches } from '@/components/ads/saved-searches';
import { MapView } from '@/components/ads/map-view';
import { Button } from '@/components/ui/button';
import { useAds } from '@/hooks/use-ads';
import type { SearchFilters as SearchFiltersType } from '@/types';

export default function AdsPage() {
  const searchParams = useSearchParams();
  const [filters, setFilters] = useState<SearchFiltersType & { page?: number }>({
    query: searchParams.get('query') || '',
    categoryId: searchParams.get('categoryId') || '',
    page: 1,
    limit: 12,
  });
  const [viewMode, setViewMode] = useState<'list' | 'map'>('list');

  const { data, isLoading, error } = useAds(filters);

  const handleFiltersChange = (newFilters: SearchFiltersType) => {
    setFilters({ ...newFilters, page: 1, limit: 12 });
  };

  const handleLoadMore = () => {
    if (data && filters.page && filters.page < data.totalPages) {
      setFilters(prev => ({ ...prev, page: (prev.page || 1) + 1 }));
    }
  };

  const ads = data?.data || [];
  const hasMore = data ? filters.page! < data.totalPages : false;

  return (
    <MainLayout>
      <div className="py-8">
        <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
          {/* Header */}
          <div className="mb-8">
            <h1 className="text-3xl font-bold text-gray-900">Browse Ads</h1>
            <p className="mt-2 text-gray-600">
              Discover amazing deals in your area
            </p>
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-4 gap-8">
            {/* Filters Sidebar */}
            <div className="lg:col-span-1">
              <div className="sticky top-4 space-y-6">
                <SearchFilters
                  onFiltersChange={handleFiltersChange}
                  initialFilters={filters}
                />
                <SavedSearches
                  onLoadSearch={handleFiltersChange}
                  currentFilters={filters}
                />
              </div>
            </div>

            {/* Results */}
            <div className="lg:col-span-3">
              {/* Results Header */}
              {data && (
                <div className="mb-6 flex items-center justify-between">
                  <div className="text-sm text-gray-600">
                    Showing {ads.length} of {data.totalCount} ads
                  </div>
                  <div className="flex items-center space-x-4">
                    {/* View Mode Toggle */}
                    <div className="flex border border-gray-300 rounded-lg overflow-hidden">
                      <button
                        onClick={() => setViewMode('list')}
                        className={`px-3 py-1 text-sm ${
                          viewMode === 'list'
                            ? 'bg-blue-600 text-white'
                            : 'bg-white text-gray-700 hover:bg-gray-50'
                        }`}
                      >
                        <svg className="w-4 h-4" fill="currentColor" viewBox="0 0 20 20">
                          <path fillRule="evenodd" d="M3 4a1 1 0 011-1h12a1 1 0 110 2H4a1 1 0 01-1-1zm0 4a1 1 0 011-1h12a1 1 0 110 2H4a1 1 0 01-1-1zm0 4a1 1 0 011-1h12a1 1 0 110 2H4a1 1 0 01-1-1zm0 4a1 1 0 011-1h12a1 1 0 110 2H4a1 1 0 01-1-1z" clipRule="evenodd" />
                        </svg>
                      </button>
                      <button
                        onClick={() => setViewMode('map')}
                        className={`px-3 py-1 text-sm ${
                          viewMode === 'map'
                            ? 'bg-blue-600 text-white'
                            : 'bg-white text-gray-700 hover:bg-gray-50'
                        }`}
                      >
                        <svg className="w-4 h-4" fill="currentColor" viewBox="0 0 20 20">
                          <path fillRule="evenodd" d="M12 1.586l-4 4v12.828l4-4V1.586zM3.707 3.293A1 1 0 002 4v10a1 1 0 00.293.707L6 18.414V5.586L3.707 3.293zM17.707 5.293L14 1.586v12.828l2.293 2.293A1 1 0 0018 16V6a1 1 0 00-.293-.707z" clipRule="evenodd" />
                        </svg>
                      </button>
                    </div>
                    
                    <div className="text-sm text-gray-600">
                      Page {data.pageNumber} of {data.totalPages}
                    </div>
                  </div>
                </div>
              )}

              {/* Content Area */}
              {viewMode === 'list' ? (
                <AdGrid
                  ads={ads}
                  isLoading={isLoading}
                  error={error?.message || null}
                  emptyMessage="No ads match your search criteria"
                />
              ) : (
                <MapView
                  ads={ads}
                  onLocationChange={(bounds) => {
                    // Handle location-based filtering
                    console.log('Search in bounds:', bounds);
                    // You could update filters here to include location bounds
                  }}
                  onAdSelect={(ad) => {
                    // Handle ad selection from map
                    console.log('Selected ad:', ad);
                  }}
                />
              )}

              {/* Load More - Only show in list view */}
              {viewMode === 'list' && hasMore && !isLoading && (
                <div className="mt-8 text-center">
                  <Button
                    variant="outline"
                    size="lg"
                    onClick={handleLoadMore}
                  >
                    Load More Ads
                  </Button>
                </div>
              )}
            </div>
          </div>
        </div>
      </div>
    </MainLayout>
  );
}