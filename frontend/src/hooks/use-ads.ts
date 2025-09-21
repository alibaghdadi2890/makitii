import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/api-client';
import { API_ENDPOINTS } from '@/config';
import { useAuthStore } from '@/stores/auth-store';
import type { Ad, PaginatedResponse, CreateAdRequest, SearchFilters } from '@/types';
import type { AdCardData } from '@/types/ad-card';
import { transformToAdCardData } from '@/types/ad-card';

export function useAds(filters?: SearchFilters & { page?: number; limit?: number }) {
  return useQuery({
    queryKey: ['ads', filters],
    queryFn: async () => {
      const params = new URLSearchParams();
      
      if (filters?.query) params.append('query', filters.query);
      if (filters?.categoryId) params.append('categoryId', filters.categoryId);
      if (filters?.minPrice) params.append('minPrice', filters.minPrice.toString());
      if (filters?.maxPrice) params.append('maxPrice', filters.maxPrice.toString());
      if (filters?.city) params.append('city', filters.city);
      if (filters?.country) params.append('country', filters.country);
      if (filters?.page) params.append('page', filters.page.toString());
      if (filters?.limit) params.append('limit', filters.limit.toString());

      const url = `${API_ENDPOINTS.ADS.LIST}?${params.toString()}`;
      const response = await apiClient.get<PaginatedResponse<Ad>>(url);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch ads');
      }

      // Transform the backend response to match our frontend structure
      const backendData = response.data;
      const transformedData = {
        ...backendData,
        data: backendData?.data?.map((ad: unknown) => transformToAdCardData(ad)) ?? []
      };
      
      return transformedData as PaginatedResponse<AdCardData>;
    },
  });
}

export function useAd(id: string) {
  return useQuery({
    queryKey: ['ad', id],
    queryFn: async () => {
      const response = await apiClient.get<Ad>(API_ENDPOINTS.ADS.DETAILS(id));
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch ad');
      }
      
      return response.data!;
    },
    enabled: !!id,
  });
}

export function useAdBySlug(slug: string) {
  return useQuery({
    queryKey: ['ad', 'slug', slug],
    queryFn: async () => {
      const response = await apiClient.get<Ad>(API_ENDPOINTS.ADS.BY_SLUG(slug));
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch ad');
      }
      
      return response.data!;
    },
    enabled: !!slug,
  });
}

export function useUserAds() {
  const { isAuthenticated } = useAuthStore();
  
  return useQuery({
    queryKey: ['user-ads'],
    queryFn: async () => {
      console.log('🔄 useUserAds: Starting API call to fetch user ads...');
      console.log('🔄 useUserAds: Endpoint:', API_ENDPOINTS.ADS.USER_ADS);
      
      const response = await apiClient.get<Ad[]>(API_ENDPOINTS.ADS.USER_ADS);
      
      console.log('🔄 useUserAds: API response received:', {
        success: response.success,
        hasData: !!response.data,
        dataLength: response.data?.length,
        error: response.error
      });
      
      if (!response.success) {
        console.error('🔄 useUserAds: API call failed:', response.error);
        throw new Error(response.error || 'Failed to fetch user ads');
      }
      
      console.log('🔄 useUserAds: API call successful, returning data');
      return response.data!;
    },
    enabled: isAuthenticated,
    retry: 3,
    retryDelay: (attemptIndex) => Math.min(1000 * 2 ** attemptIndex, 30000),
  });
}

export function useCreateAd() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (data: CreateAdRequest) => {
      const response = await apiClient.post<Ad>(API_ENDPOINTS.ADS.CREATE, data);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to create ad');
      }
      
      return response.data!;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['ads'] });
      queryClient.invalidateQueries({ queryKey: ['user-ads'] });
    },
  });
}

export function useUpdateAd() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ id, data }: { id: string; data: CreateAdRequest }) => {
      const response = await apiClient.put<Ad>(API_ENDPOINTS.ADS.UPDATE(id), data);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to update ad');
      }
      
      return response.data!;
    },
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['ads'] });
      queryClient.invalidateQueries({ queryKey: ['user-ads'] });
      queryClient.invalidateQueries({ queryKey: ['ad', data.id] });
    },
  });
}

export function useDeleteAd() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (id: string) => {
      const response = await apiClient.delete(API_ENDPOINTS.ADS.DELETE(id));
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to delete ad');
      }
      
      return response.data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['ads'] });
      queryClient.invalidateQueries({ queryKey: ['user-ads'] });
    },
  });
}

export function usePublishAd() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (id: string) => {
      const response = await apiClient.post<Ad>(API_ENDPOINTS.ADS.PUBLISH(id));
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to publish ad');
      }
      
      return response.data!;
    },
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['ads'] });
      queryClient.invalidateQueries({ queryKey: ['user-ads'] });
      queryClient.invalidateQueries({ queryKey: ['ad', data.id] });
    },
  });
}