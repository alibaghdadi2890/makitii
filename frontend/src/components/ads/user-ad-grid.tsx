import { UserAdCard } from './user-ad-card';
import { Spinner } from '@/components/ui/spinner';
import { Alert, AlertDescription } from '@/components/ui/alert';
import type { AdCardData } from '@/types/ad-card';

interface UserAdGridProps {
  ads: AdCardData[];
  isLoading?: boolean;
  error?: string | null;
  emptyMessage?: string;
  showActions?: boolean;
}

export function UserAdGrid({ 
  ads, 
  isLoading = false, 
  error = null, 
  emptyMessage = "No ads found",
  showActions = true 
}: UserAdGridProps) {
  if (isLoading) {
    return (
      <div className="flex justify-center items-center py-12">
        <Spinner size="lg" />
      </div>
    );
  }

  if (error) {
    return (
      <Alert variant="destructive">
        <AlertDescription>{error}</AlertDescription>
      </Alert>
    );
  }

  if (ads.length === 0) {
    return (
      <div className="text-center py-12">
        <div className="text-gray-500 text-lg mb-2">
          {emptyMessage}
        </div>
        <p className="text-gray-400">
          Create your first ad to get started!
        </p>
      </div>
    );
  }

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
      {ads.map((ad) => (
        <UserAdCard key={ad.id} ad={ad} showActions={showActions} />
      ))}
    </div>
  );
}