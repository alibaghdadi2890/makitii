'use client';

import { Card, CardContent } from '@/components/ui/card';
import { Spinner } from '@/components/ui/spinner';
import { RatingDisplay } from '@/components/ui/star-rating';
import { useUserRating } from '@/hooks/use-reviews';

interface RatingSummaryProps {
  userId: string;
  showBreakdown?: boolean;
  className?: string;
}

export function RatingSummary({ userId, showBreakdown = true, className = '' }: RatingSummaryProps) {
  const { data: rating, isLoading, error } = useUserRating(userId);

  if (isLoading) {
    return (
      <Card className={className}>
        <CardContent className="p-6">
          <div className="flex items-center justify-center py-4">
            <Spinner size="md" />
          </div>
        </CardContent>
      </Card>
    );
  }

  if (error || !rating) {
    return (
      <Card className={className}>
        <CardContent className="p-6">
          <div className="text-center py-4">
            <p className="text-gray-500">No ratings yet</p>
          </div>
        </CardContent>
      </Card>
    );
  }

  const getPercentage = (count: number) => {
    if (rating.totalReviews === 0) return 0;
    return (count / rating.totalReviews) * 100;
  };

  return (
    <Card className={className}>
      <CardContent className="p-6">
        <div className="space-y-6">
          {/* Overall Rating */}
          <div className="text-center">
            <div className="text-3xl font-bold text-gray-900 mb-2">
              {rating.averageRating.toFixed(1)}
            </div>
            <RatingDisplay
              rating={rating.averageRating}
              totalReviews={rating.totalReviews}
              size="lg"
              className="justify-center"
            />
          </div>

          {/* Rating Breakdown */}
          {showBreakdown && rating.totalReviews > 0 && (
            <div className="space-y-3">
              <h4 className="font-medium text-gray-900">Rating Breakdown</h4>
              {[5, 4, 3, 2, 1].map((stars) => {
                const count = rating.ratingBreakdown[stars as keyof typeof rating.ratingBreakdown];
                const percentage = getPercentage(count);
                
                return (
                  <div key={stars} className="flex items-center space-x-3">
                    <div className="flex items-center space-x-1 w-16">
                      <span className="text-sm text-gray-600">{stars}</span>
                      <svg className="w-4 h-4 text-yellow-400 fill-current">
                        <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
                      </svg>
                    </div>
                    
                    <div className="flex-1">
                      <div className="bg-gray-200 rounded-full h-2">
                        <div
                          className="bg-yellow-400 h-2 rounded-full transition-all duration-300"
                          style={{ width: `${percentage}%` }}
                        />
                      </div>
                    </div>
                    
                    <div className="w-12 text-right">
                      <span className="text-sm text-gray-600">{count}</span>
                    </div>
                  </div>
                );
              })}
            </div>
          )}

          {/* Quick Stats */}
          <div className="grid grid-cols-2 gap-4 pt-4 border-t">
            <div className="text-center">
              <div className="text-lg font-semibold text-gray-900">
                {rating.totalReviews}
              </div>
              <div className="text-sm text-gray-500">
                Total Reviews
              </div>
            </div>
            <div className="text-center">
              <div className="text-lg font-semibold text-gray-900">
                {rating.averageRating >= 4.5 ? '⭐' : rating.averageRating >= 4 ? '👍' : rating.averageRating >= 3 ? '👌' : '⚠️'}
              </div>
              <div className="text-sm text-gray-500">
                {rating.averageRating >= 4.5 ? 'Excellent' : 
                 rating.averageRating >= 4 ? 'Very Good' : 
                 rating.averageRating >= 3 ? 'Good' : 
                 rating.averageRating >= 2 ? 'Fair' : 'Poor'}
              </div>
            </div>
          </div>
        </div>
      </CardContent>
    </Card>
  );
}

interface CompactRatingProps {
  userId: string;
  showCount?: boolean;
  size?: 'sm' | 'md' | 'lg';
  className?: string;
}

export function CompactRating({ userId, showCount = true, size = 'md', className = '' }: CompactRatingProps) {
  const { data: rating, isLoading } = useUserRating(userId);

  if (isLoading) {
    return (
      <div className={`flex items-center space-x-2 ${className}`}>
        <div className="animate-pulse flex space-x-1">
          {[1, 2, 3, 4, 5].map((i) => (
            <div key={i} className="w-4 h-4 bg-gray-300 rounded"></div>
          ))}
        </div>
      </div>
    );
  }

  if (!rating || rating.totalReviews === 0) {
    return (
      <div className={`text-sm text-gray-500 ${className}`}>
        No ratings yet
      </div>
    );
  }

  return (
    <div className={className}>
      <RatingDisplay
        rating={rating.averageRating}
        totalReviews={rating.totalReviews}
        size={size}
        showText={showCount}
      />
    </div>
  );
}