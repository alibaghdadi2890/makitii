'use client';

import Link from 'next/link';
import { Button } from '@/components/ui/button';
import { Card } from '@/components/ui/card';
import { useUserAds } from '@/hooks/use-ads';
import { UserAdGrid } from '@/components/ads/user-ad-grid';
import { transformToAdCardData } from '@/types/ad-card';

export default function DashboardPage() {
  const { data: userAds, isLoading, error, isError, isFetching, fetchStatus } = useUserAds();

  // Debug logging
  console.log('📊 Dashboard: useUserAds status:', {
    isLoading,
    isError,
    isFetching,
    fetchStatus,
    hasData: !!userAds,
    dataLength: userAds?.length,
    error: error?.message
  });

  const transformedAds = userAds?.map(transformToAdCardData) || [];

  return (
    <div className="space-y-8">
      {/* Quick Actions */}
      <Card className="p-6">
        <h2 className="text-xl font-semibold text-gray-900 mb-4">Quick Actions</h2>
        <div className="flex flex-wrap gap-4">
          <Button asChild>
            <Link href="/dashboard/ads/new">
              Create New Ad
            </Link>
          </Button>
          <Button variant="outline" asChild>
            <Link href="/dashboard/profile">
              Edit Profile
            </Link>
          </Button>
          <Button variant="outline" asChild>
            <Link href="/dashboard/reviews">
              My Reviews
            </Link>
          </Button>
          <Button variant="outline" asChild>
            <Link href="/dashboard/messages">
              Messages
            </Link>
          </Button>
        </div>
      </Card>

      {/* My Ads */}
      <div>
        <div className="mb-6 flex items-center justify-between">
          <h2 className="text-xl font-semibold text-gray-900">My Ads</h2>
          <Button variant="outline" asChild>
            <Link href="/dashboard/ads">
              View All
            </Link>
          </Button>
        </div>

        <UserAdGrid
          ads={transformedAds.slice(0, 6)} // Show only first 6 ads
          isLoading={isLoading}
          error={error?.message || null}
          emptyMessage="You haven't created any ads yet. Create your first ad to get started!"
          showActions={true}
        />
      </div>
    </div>
  );
}