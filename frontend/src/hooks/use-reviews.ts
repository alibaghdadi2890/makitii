import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/api-client';
import { API_ENDPOINTS } from '@/config';
import { useAuthStore } from '@/stores/auth-store';
import type { Review, UserRating } from '@/types';

// Review hooks

export interface CreateReviewRequest {
  revieweeId: string;
  adId?: string;
  rating: number;
  comment: string;
  isPublic: boolean;
}

export interface UpdateReviewRequest {
  rating?: number;
  comment?: string;
  isPublic?: boolean;
}

export interface ReviewListParams {
  userId?: string;
  adId?: string;
  page?: number;
  limit?: number;
}

export interface ReviewListResponse {
  reviews: Review[];
  totalCount: number;
  page: number;
  limit: number;
  totalPages: number;
}

export function useReviews(params: ReviewListParams = {}) {
  const searchParams = new URLSearchParams();
  
  if (params.userId) searchParams.set('userId', params.userId);
  if (params.adId) searchParams.set('adId', params.adId);
  if (params.page) searchParams.set('page', params.page.toString());
  if (params.limit) searchParams.set('limit', params.limit.toString());

  const queryString = searchParams.toString();
  const url = `${API_ENDPOINTS.REVIEWS.LIST}${queryString ? `?${queryString}` : ''}`;

  return useQuery({
    queryKey: ['reviews', params],
    queryFn: async () => {
      const response = await apiClient.get<ReviewListResponse>(url);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch reviews');
      }
      
      return response.data!;
    },
  });
}

export function useUserReviews(userId: string, params: { page?: number; limit?: number } = {}) {
  const searchParams = new URLSearchParams();
  if (params.page) searchParams.set('page', params.page.toString());
  if (params.limit) searchParams.set('limit', params.limit.toString());

  const queryString = searchParams.toString();
  const url = `${API_ENDPOINTS.REVIEWS.USER_REVIEWS(userId)}${queryString ? `?${queryString}` : ''}`;

  return useQuery({
    queryKey: ['user-reviews', userId, params],
    queryFn: async () => {
      const response = await apiClient.get<ReviewListResponse>(url);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch user reviews');
      }
      
      return response.data!;
    },
    enabled: !!userId,
  });
}

export function useMyReviews() {
  const { isAuthenticated } = useAuthStore();
  
  return useQuery({
    queryKey: ['my-reviews'],
    queryFn: async () => {
      const response = await apiClient.get<ReviewListResponse>(API_ENDPOINTS.REVIEWS.MY_REVIEWS);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch my reviews');
      }
      
      return response.data!;
    },
    enabled: isAuthenticated,
  });
}

export function useUserRating(userId: string) {
  return useQuery({
    queryKey: ['user-rating', userId],
    queryFn: async () => {
      const response = await apiClient.get<UserRating>(`/api/users/${userId}/rating`);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch user rating');
      }
      
      return response.data!;
    },
    enabled: !!userId,
  });
}

export function useCreateReview() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (data: CreateReviewRequest) => {
      const response = await apiClient.post<Review>(API_ENDPOINTS.REVIEWS.CREATE, data);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to create review');
      }
      
      return response.data!;
    },
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['reviews'] });
      queryClient.invalidateQueries({ queryKey: ['user-reviews', data.revieweeId] });
      queryClient.invalidateQueries({ queryKey: ['user-rating', data.revieweeId] });
      queryClient.invalidateQueries({ queryKey: ['my-reviews'] });
    },
  });
}

export function useUpdateReview() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ id, ...data }: UpdateReviewRequest & { id: string }) => {
      const response = await apiClient.put<Review>(API_ENDPOINTS.REVIEWS.UPDATE(id), data);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to update review');
      }
      
      return response.data!;
    },
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['reviews'] });
      queryClient.invalidateQueries({ queryKey: ['user-reviews', data.revieweeId] });
      queryClient.invalidateQueries({ queryKey: ['user-rating', data.revieweeId] });
      queryClient.invalidateQueries({ queryKey: ['my-reviews'] });
    },
  });
}

export function useDeleteReview() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (id: string) => {
      const response = await apiClient.delete(API_ENDPOINTS.REVIEWS.DELETE(id));
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to delete review');
      }
      
      return response.data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['reviews'] });
      queryClient.invalidateQueries({ queryKey: ['user-reviews'] });
      queryClient.invalidateQueries({ queryKey: ['user-rating'] });
      queryClient.invalidateQueries({ queryKey: ['my-reviews'] });
    },
  });
}