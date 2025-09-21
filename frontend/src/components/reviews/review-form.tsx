'use client';

import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Card, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Textarea } from '@/components/ui/textarea';
import { StarRating } from '@/components/ui/star-rating';
import { FormField } from '@/components/forms/form-field';
import { useCreateReview } from '@/hooks/use-reviews';

const reviewSchema = z.object({
  rating: z.number().min(1, 'Please select a rating').max(5, 'Rating cannot exceed 5 stars'),
  comment: z.string().min(10, 'Review must be at least 10 characters').max(1000, 'Review cannot exceed 1000 characters'),
  isPublic: z.boolean().default(true),
});

type ReviewFormData = z.infer<typeof reviewSchema>;

interface ReviewFormProps {
  revieweeId: string;
  revieweeName: string;
  adId?: string;
  adTitle?: string;
  onSuccess?: () => void;
  onCancel?: () => void;
}

export function ReviewForm({
  revieweeId,
  revieweeName,
  adId,
  adTitle,
  onSuccess,
  onCancel,
}: ReviewFormProps) {
  const [rating, setRating] = useState(0);
  const createReview = useCreateReview();

  const form = useForm<ReviewFormData>({
    resolver: zodResolver(reviewSchema),
    defaultValues: {
      rating: 0,
      comment: '',
      isPublic: true,
    },
  });

  const onSubmit = async (data: ReviewFormData) => {
    try {
      await createReview.mutateAsync({
        revieweeId,
        adId,
        rating: data.rating,
        comment: data.comment,
        isPublic: data.isPublic,
      });
      
      form.reset();
      setRating(0);
      onSuccess?.();
    } catch (error) {
      console.error('Failed to create review:', error);
    }
  };

  const handleRatingChange = (newRating: number) => {
    setRating(newRating);
    form.setValue('rating', newRating);
    form.clearErrors('rating');
  };

  return (
    <Card>
      <CardContent className="p-6">
        <div className="mb-6">
          <h3 className="text-lg font-semibold text-gray-900">
            Write a Review for {revieweeName}
          </h3>
          {adTitle && (
            <p className="text-sm text-gray-600 mt-1">
              Regarding: <span className="font-medium">{adTitle}</span>
            </p>
          )}
        </div>

        <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-6">
          {/* Rating */}
          <FormField
            label="Rating"
            required
            error={form.formState.errors.rating?.message}
          >
            <div className="flex flex-col space-y-2">
              <StarRating
                rating={rating}
                onRatingChange={handleRatingChange}
                size="lg"
              />
              {rating > 0 && (
                <p className="text-sm text-gray-600">
                  {rating === 1 && 'Poor'}
                  {rating === 2 && 'Fair'}
                  {rating === 3 && 'Good'}
                  {rating === 4 && 'Very Good'}
                  {rating === 5 && 'Excellent'}
                </p>
              )}
            </div>
          </FormField>

          {/* Comment */}
          <FormField
            label="Review"
            required
            error={form.formState.errors.comment?.message}
            description="Share your experience with this user"
          >
            <Textarea
              {...form.register('comment')}
              placeholder="Tell others about your experience..."
              rows={4}
              className={form.formState.errors.comment ? 'border-red-500' : ''}
            />
            <div className="text-xs text-gray-500 mt-1">
              {form.watch('comment')?.length || 0} / 1000 characters
            </div>
          </FormField>

          {/* Privacy Setting */}
          <FormField label="Privacy">
            <label className="flex items-center space-x-2">
              <input
                {...form.register('isPublic')}
                type="checkbox"
                className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500"
              />
              <span className="text-sm text-gray-700">
                Make this review public (others can see it)
              </span>
            </label>
          </FormField>

          {/* Guidelines */}
          <div className="bg-blue-50 p-4 rounded-lg">
            <h4 className="text-sm font-medium text-blue-900 mb-2">Review Guidelines</h4>
            <ul className="text-xs text-blue-800 space-y-1">
              <li>• Be honest and constructive in your feedback</li>
              <li>• Focus on your actual experience with this user</li>
              <li>• Keep it professional and respectful</li>
              <li>• Don't include personal information</li>
              <li>• Reviews cannot be edited once submitted</li>
            </ul>
          </div>

          {/* Action Buttons */}
          <div className="flex space-x-3">
            <Button
              type="submit"
              disabled={createReview.isPending || !form.formState.isValid}
              className="flex-1"
            >
              {createReview.isPending ? 'Submitting...' : 'Submit Review'}
            </Button>
            {onCancel && (
              <Button type="button" variant="outline" onClick={onCancel}>
                Cancel
              </Button>
            )}
          </div>
        </form>
      </CardContent>
    </Card>
  );
}