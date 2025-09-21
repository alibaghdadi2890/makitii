import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/api-client';
import { API_ENDPOINTS } from '@/config';
import type { Ad, CreateAdRequest } from '@/types';

// Admin ads hooks using the admin API endpoints

export interface AdminAdListParams {
  page?: number;
  limit?: number;
  status?: 'Draft' | 'PendingApproval' | 'Approved' | 'Rejected' | 'Expired' | 'Sold';
  category?: string;
  search?: string;
}

export interface AdminAd extends Ad {
  user: {
    id: string;
    firstName: string;
    lastName: string;
    email: string;
    city?: string;
  };
  moderationNotes?: string;
  moderatedBy?: string;
  moderatedAt?: string;
}

export interface AdminAdListResponse {
  data: AdminAd[];
  totalCount: number;
  page: number;
  limit: number;
  totalPages: number;
}

export function useAdminAds(params: AdminAdListParams = {}) {
  const searchParams = new URLSearchParams();
  
  if (params.page) searchParams.set('page', params.page.toString());
  if (params.limit) searchParams.set('limit', params.limit.toString());
  if (params.status) searchParams.set('status', params.status);
  if (params.category) searchParams.set('category', params.category);
  if (params.search) searchParams.set('search', params.search);

  const queryString = searchParams.toString();
  const url = `${API_ENDPOINTS.ADMIN.ADS.LIST}${queryString ? `?${queryString}` : ''}`;

  return useQuery({
    queryKey: ['admin-ads', params],
    queryFn: async () => {
      const response = await apiClient.adminGet<AdminAdListResponse>(url);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch ads');
      }
      
      return response.data!;
    },
  });
}

export function useAdminAd(id: string) {
  return useQuery({
    queryKey: ['admin-ad', id],
    queryFn: async () => {
      const response = await apiClient.adminGet<AdminAd>(API_ENDPOINTS.ADMIN.ADS.DETAILS(id));
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch ad');
      }
      
      return response.data!;
    },
    enabled: !!id,
  });
}

export interface UpdateAdStatusRequest {
  status: 'Draft' | 'PendingApproval' | 'Approved' | 'Rejected' | 'Expired' | 'Sold';
  moderationNotes?: string;
  rejectionReason?: string;
}

export function useUpdateAdStatus() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ id, ...data }: UpdateAdStatusRequest & { id: string }) => {
      const response = await apiClient.adminPut<AdminAd>(
        API_ENDPOINTS.ADMIN.ADS.UPDATE_STATUS(id), 
        data
      );
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to update ad status');
      }
      
      return response.data!;
    },
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['admin-ads'] });
      queryClient.invalidateQueries({ queryKey: ['admin-ad', data.id] });
    },
  });
}

export function useDeleteAdminAd() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (id: string) => {
      const response = await apiClient.adminDelete(API_ENDPOINTS.ADMIN.ADS.DELETE(id));
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to delete ad');
      }
      
      return response.data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin-ads'] });
    },
  });
}

export function useCreateOrganizationAd() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ organizationId, adData }: { organizationId: string; adData: CreateAdRequest }) => {
      const response = await apiClient.adminPost<Ad>(
        API_ENDPOINTS.ADMIN.ADS.CREATE_ORGANIZATION_AD(organizationId),
        adData
      );
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to create organization ad');
      }
      
      return response.data!;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin-ads'] });
    },
  });
}