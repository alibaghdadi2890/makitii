import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/api-client';
import { API_ENDPOINTS } from '@/config';
import type { Category, ChangeStatus } from '@/types';

// Admin categories hooks using the admin API endpoints

export function useAdminCategories(includeInactive = true) {
  return useQuery({
    queryKey: ['admin-categories', includeInactive],
    queryFn: async () => {
      const url = `${API_ENDPOINTS.ADMIN.CATEGORIES.LIST}?includeInactive=${includeInactive}`;
      const response = await apiClient.adminGet<Category[]>(url);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch categories');
      }
      
      return response.data!;
    },
  });
}

export function useAdminCategory(id: string) {
  return useQuery({
    queryKey: ['admin-category', id],
    queryFn: async () => {
      const response = await apiClient.adminGet<Category>(API_ENDPOINTS.ADMIN.CATEGORIES.DETAILS(id));
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch category');
      }
      
      return response.data!;
    },
    enabled: !!id,
  });
}

export interface CreateCategoryRequest {
  name: string;
  description?: string;
  slug?: string;
  iconUrl?: string;
  imageUrl?: string;
  parentId?: string;
  isActive: boolean;
  displayOrder: number;
  isFeatured?: boolean;
  properties?: CategoryPropertyRequest[];
}

export interface CategoryPropertyRequest {
  id?: string;
  changeStatus?: ChangeStatus;
  name: string;
  displayName: string;
  description?: string;
  propertyType: string;
  isRequired: boolean;
  isSearchable: boolean;
  isFilterable: boolean;
  displayOrder: number;
  defaultValue?: string;
  validationRules?: string;
  options: string[];
  minLength?: number;
  maxLength?: number;
  minValue?: number;
  maxValue?: number;
  placeholder?: string;
  helpText?: string;
  isActive: boolean;
}

export interface UpdateCategoryRequest {
  id: string;
  name: string;
  description?: string;
  slug?: string;
  iconUrl?: string;
  imageUrl?: string;
  parentCategoryId?: string;
  isActive: boolean;
  displayOrder: number;
  isFeatured?: boolean;
  properties?: CategoryPropertyRequest[];
}

export function useCreateAdminCategory() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (data: CreateCategoryRequest) => {
      const response = await apiClient.adminPost<Category>(API_ENDPOINTS.ADMIN.CATEGORIES.CREATE, data);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to create category');
      }
      
      return response.data!;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin-categories'] });
      queryClient.invalidateQueries({ queryKey: ['categories'] }); // Also invalidate public categories
    },
  });
}

export function useUpdateAdminCategory() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ id, ...data }: UpdateCategoryRequest) => {
      // Use admin client for admin endpoints
      const response = await apiClient.adminPut ? 
        await apiClient.adminPut<Category>(API_ENDPOINTS.ADMIN.CATEGORIES.UPDATE(id), data) :
        await apiClient.put<Category>(API_ENDPOINTS.ADMIN.CATEGORIES.UPDATE(id), data);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to update category');
      }
      
      return response.data!;
    },
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['admin-categories'] });
      queryClient.invalidateQueries({ queryKey: ['admin-category', data.id] });
      queryClient.invalidateQueries({ queryKey: ['categories'] }); // Also invalidate public categories
    },
  });
}

export function useDeleteAdminCategory() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (id: string) => {
      // Use admin client for admin endpoints
      const response = await apiClient.adminDelete ?
        await apiClient.adminDelete(API_ENDPOINTS.ADMIN.CATEGORIES.DELETE(id)) :
        await apiClient.delete(API_ENDPOINTS.ADMIN.CATEGORIES.DELETE(id));
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to delete category');
      }
      
      return response.data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin-categories'] });
      queryClient.invalidateQueries({ queryKey: ['categories'] }); // Also invalidate public categories
    },
  });
}