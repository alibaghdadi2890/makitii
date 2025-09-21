import { useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/api-client';
import { API_ENDPOINTS } from '@/config';
import type { ImageUploadResponse } from '@/types';

export function useImageUpload() {
  return useMutation({
    mutationFn: async (file: File): Promise<ImageUploadResponse> => {
      const response = await apiClient.uploadFile<ImageUploadResponse>(
        API_ENDPOINTS.IMAGES.UPLOAD,
        file
      );
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to upload image');
      }
      
      return response.data!;
    },
  });
}

export function useDeleteTempImage() {
  return useMutation({
    mutationFn: async (tempId: string) => {
      const response = await apiClient.delete(
        API_ENDPOINTS.IMAGES.DELETE_TEMP(tempId)
      );
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to delete temporary image');
      }
      
      return response.data;
    },
  });
}

export function useDeletePermanentImage() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (fileName: string) => {
      const response = await apiClient.delete(
        API_ENDPOINTS.IMAGES.DELETE_PERMANENT(fileName)
      );
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to delete image');
      }
      
      return response.data;
    },
    onSuccess: () => {
      // Invalidate relevant queries after deleting an image
      queryClient.invalidateQueries({ queryKey: ['ads'] });
      queryClient.invalidateQueries({ queryKey: ['user-ads'] });
    },
  });
}