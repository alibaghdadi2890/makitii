import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/api-client';
import { useAuthStore } from '@/stores/auth-store';
import type { 
  Organization, 
  OrganizationRequest,
  CreateOrganizationRequestRequest,
  UpdateOrganizationRequest,
  OrganizationMember,
  PaginatedResponse,
  Ad
} from '@/types';

// Organization Queries
export const useOrganization = (id?: string) => {
  return useQuery({
    queryKey: ['organization', id],
    queryFn: () => apiClient.getOrganization(id!),
    enabled: !!id,
    select: (data) => data.data,
  });
};

export const useOrganizationAds = (id?: string, page = 1, limit = 20) => {
  return useQuery({
    queryKey: ['organization-ads', id, page, limit],
    queryFn: () => apiClient.getOrganizationAds(id!, page, limit),
    enabled: !!id,
    select: (data) => data.data,
  });
};

export const useMyOrganizations = () => {
  const { isAuthenticated } = useAuthStore();
  
  return useQuery({
    queryKey: ['my-organizations'],
    queryFn: () => apiClient.getMyOrganizations(),
    enabled: isAuthenticated,
    select: (data) => data.data,
  });
};

export const useMyOrganizationRequest = () => {
  const { isAuthenticated } = useAuthStore();
  
  return useQuery({
    queryKey: ['my-organization-request'],
    queryFn: () => apiClient.getMyOrganizationRequest(),
    enabled: isAuthenticated,
    select: (data) => data.data,
    retry: false, // Don't retry if user has no request
  });
};

export const useOrganizationMembers = (id?: string) => {
  const { isAuthenticated } = useAuthStore();
  
  return useQuery({
    queryKey: ['organization-members', id],
    queryFn: () => apiClient.getOrganizationMembers(id!),
    enabled: !!id && isAuthenticated,
    select: (data) => data.data,
  });
};

export const useSubmitOrganizationRequest = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: CreateOrganizationRequestRequest) => 
      apiClient.submitOrganizationRequest(data),
    onSuccess: () => {
      // Invalidate and refetch the user's organization request
      queryClient.invalidateQueries({ queryKey: ['my-organization-request'] });
    },
  });
};

// Organization Mutations
export const useUpdateOrganization = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ organizationId, organizationData }: { organizationId: string; organizationData: UpdateOrganizationRequest }) => 
      apiClient.updateMyOrganization(organizationId, organizationData),
    onSuccess: (_, variables) => {
      // Invalidate and refetch user's organizations
      queryClient.invalidateQueries({ queryKey: ['my-organizations'] });
      // Also invalidate the specific organization if it was fetched
      queryClient.invalidateQueries({ queryKey: ['organization', variables.organizationId] });
    },
  });
};

// Hook to check if user has an organization or pending request
export const useOrganizationStatus = () => {
  const { data: organizations, isLoading: organizationsLoading } = useMyOrganizations();
  const { data: request, isLoading: requestLoading } = useMyOrganizationRequest();

  const isLoading = organizationsLoading || requestLoading;
  const hasOrganizations = organizations && organizations.length > 0;
  const hasPendingRequest = request && request.status === 'Pending';
  const hasApprovedRequest = request && request.status === 'Approved';
  const hasRejectedRequest = request && request.status === 'Rejected';

  return {
    isLoading,
    hasOrganizations,
    hasPendingRequest,
    hasApprovedRequest,
    hasRejectedRequest,
    organizations,
    request,
    canSubmitRequest: !isLoading && !hasOrganizations && !hasPendingRequest,
  };
};