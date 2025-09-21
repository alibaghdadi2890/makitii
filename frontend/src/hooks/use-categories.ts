import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/lib/api-client';
import { API_ENDPOINTS } from '@/config';
import type { Category, CategoryProperty } from '@/types';

export function useCategories() {
  return useQuery({
    queryKey: ['categories'],
    queryFn: async () => {
      const response = await apiClient.get<Category[]>(API_ENDPOINTS.CATEGORIES.LIST);
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch categories');
      }
      
      return response.data!;
    },
  });
}

export function useCategory(id: string) {
  return useQuery({
    queryKey: ['category', id],
    queryFn: async () => {
      const response = await apiClient.get<Category>(API_ENDPOINTS.CATEGORIES.DETAILS(id));
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch category');
      }
      
      return response.data!;
    },
    enabled: !!id,
  });
}

