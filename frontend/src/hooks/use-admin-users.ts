import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/api-client';
import { API_ENDPOINTS } from '@/config';

// Admin users hooks using the admin API endpoints

export interface AdminUser {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  city?: string;
  isActive: boolean;
  roles: string[];
  lastLoginAt?: string;
  createdAt: string;
  modifiedAt: string;
  totalAds: number;
  approvedAds: number;
  pendingAds: number;
  rejectedAds: number;
}

export interface AdminUserListParams {
  page?: number;
  limit?: number;
  status?: 'active' | 'inactive';
  role?: string;
  search?: string;
}

export interface AdminUserListResponse {
  data: AdminUser[];
  totalCount: number;
  page: number;
  limit: number;
  totalPages: number;
}

export function useAdminUsers(params: AdminUserListParams = {}) {
  const searchParams = new URLSearchParams();
  
  if (params.page) searchParams.set('page', params.page.toString());
  if (params.limit) searchParams.set('limit', params.limit.toString());
  if (params.status) searchParams.set('status', params.status);
  if (params.role) searchParams.set('role', params.role);
  if (params.search) searchParams.set('search', params.search);

  const queryString = searchParams.toString();
  const url = `${API_ENDPOINTS.ADMIN.USERS.LIST}${queryString ? `?${queryString}` : ''}`;

  return useQuery({
    queryKey: ['admin-users', params],
    queryFn: async () => {
      const response = await apiClient.adminGet<AdminUserListResponse>(url);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch users');
      }
      
      return response.data!;
    },
  });
}

export function useAdminUser(id: string) {
  return useQuery({
    queryKey: ['admin-user', id],
    queryFn: async () => {
      const response = await apiClient.adminGet<AdminUser>(API_ENDPOINTS.ADMIN.USERS.DETAILS(id));
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch user');
      }
      
      return response.data!;
    },
    enabled: !!id,
  });
}

export interface UpdateUserRequest {
  firstName?: string;
  lastName?: string;
  email?: string;
  city?: string;
  isActive?: boolean;
  roles?: string[];
}

export function useUpdateAdminUser() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ id, ...data }: UpdateUserRequest & { id: string }) => {
      const response = await apiClient.adminPut<AdminUser>(
        API_ENDPOINTS.ADMIN.USERS.UPDATE(id), 
        data
      );
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to update user');
      }
      
      return response.data!;
    },
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['admin-users'] });
      queryClient.invalidateQueries({ queryKey: ['admin-user', data.id] });
    },
  });
}

export function useDeleteAdminUser() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (id: string) => {
      const response = await apiClient.adminDelete(API_ENDPOINTS.ADMIN.USERS.DELETE(id));
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to delete user');
      }
      
      return response.data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin-users'] });
    },
  });
}