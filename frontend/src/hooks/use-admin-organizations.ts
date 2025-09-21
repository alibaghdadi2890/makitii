import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/api-client';
import type { 
  Organization, 
  OrganizationRequest,
  CreateOrganizationRequest,
  UpdateOrganizationRequest,
  AddMemberRequest,
  ApproveOrganizationRequestRequest,
  RejectOrganizationRequestRequest,
  OrganizationMember,
  PaginatedResponse,
  OrganizationStatistics,
  OrganizationRequestStatistics
} from '@/types';

export interface OrganizationFilters {
  page?: number;
  limit?: number;
  search?: string;
  status?: string;
  city?: string;
  country?: string;
  sortBy?: string;
  sortOrder?: string;
}

export interface OrganizationRequestFilters {
  page?: number;
  limit?: number;
  search?: string;
  status?: string;
  fromDate?: string;
  toDate?: string;
  sortBy?: string;
  sortOrder?: string;
}

// Admin Organization Queries
export const useAdminOrganizations = (filters?: OrganizationFilters) => {
  return useQuery({
    queryKey: ['admin-organizations', filters],
    queryFn: () => apiClient.adminGetOrganizations(filters),
    select: (data) => data.data,
  });
};

export const useAdminOrganization = (id?: string) => {
  return useQuery({
    queryKey: ['admin-organization', id],
    queryFn: () => apiClient.adminGetOrganization(id!),
    enabled: !!id,
    select: (data) => data.data,
  });
};

export const useAdminOrganizationMembers = (id?: string) => {
  return useQuery({
    queryKey: ['admin-organization-members', id],
    queryFn: () => apiClient.adminGetOrganizationMembers(id!),
    enabled: !!id,
    select: (data) => data.data,
  });
};

export const useAdminOrganizationRequests = (filters?: OrganizationRequestFilters) => {
  return useQuery({
    queryKey: ['admin-organization-requests', filters],
    queryFn: () => apiClient.adminGetOrganizationRequests(filters),
    select: (data) => data.data,
  });
};

export const useAdminOrganizationRequest = (id?: string) => {
  return useQuery({
    queryKey: ['admin-organization-request', id],
    queryFn: () => apiClient.adminGetOrganizationRequest(id!),
    enabled: !!id,
    select: (data) => data.data,
  });
};

export const useAdminPendingOrganizationRequests = () => {
  return useQuery({
    queryKey: ['admin-pending-organization-requests'],
    queryFn: () => apiClient.adminGetPendingOrganizationRequests(),
    select: (data) => data.data,
  });
};

export const useAdminOrganizationStatistics = () => {
  return useQuery({
    queryKey: ['admin-organization-statistics'],
    queryFn: () => apiClient.adminGetOrganizationStatistics(),
    select: (data) => data.data,
  });
};

export const useAdminOrganizationRequestStatistics = () => {
  return useQuery({
    queryKey: ['admin-organization-request-statistics'],
    queryFn: () => apiClient.adminGetOrganizationRequestStatistics(),
    select: (data) => data.data,
  });
};

// Admin Organization Mutations
export const useAdminCreateOrganization = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: CreateOrganizationRequest) => 
      apiClient.adminCreateOrganization(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin-organizations'] });
      queryClient.invalidateQueries({ queryKey: ['admin-organization-statistics'] });
    },
  });
};

export const useAdminUpdateOrganization = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdateOrganizationRequest }) => 
      apiClient.adminUpdateOrganization(id, data),
    onSuccess: (_, variables) => {
      queryClient.invalidateQueries({ queryKey: ['admin-organizations'] });
      queryClient.invalidateQueries({ queryKey: ['admin-organization', variables.id] });
    },
  });
};

export const useAdminDeleteOrganization = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => apiClient.adminDeleteOrganization(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin-organizations'] });
      queryClient.invalidateQueries({ queryKey: ['admin-organization-statistics'] });
    },
  });
};

export const useAdminAddOrganizationMember = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: AddMemberRequest }) => 
      apiClient.adminAddOrganizationMember(id, data),
    onSuccess: (_, variables) => {
      queryClient.invalidateQueries({ queryKey: ['admin-organization-members', variables.id] });
      queryClient.invalidateQueries({ queryKey: ['admin-organization', variables.id] });
    },
  });
};

export const useAdminUpdateMemberRole = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ organizationId, userId, role }: { 
      organizationId: string; 
      userId: string; 
      role: string; 
    }) => apiClient.adminUpdateMemberRole(organizationId, userId, role),
    onSuccess: (_, variables) => {
      queryClient.invalidateQueries({ queryKey: ['admin-organization-members', variables.organizationId] });
      queryClient.invalidateQueries({ queryKey: ['admin-organization', variables.organizationId] });
    },
  });
};

export const useAdminRemoveOrganizationMember = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ organizationId, userId }: { organizationId: string; userId: string }) => 
      apiClient.adminRemoveOrganizationMember(organizationId, userId),
    onSuccess: (_, variables) => {
      queryClient.invalidateQueries({ queryKey: ['admin-organization-members', variables.organizationId] });
      queryClient.invalidateQueries({ queryKey: ['admin-organization', variables.organizationId] });
    },
  });
};

// Admin Organization Request Mutations
export const useAdminApproveOrganizationRequest = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: ApproveOrganizationRequestRequest }) => 
      apiClient.adminApproveOrganizationRequest(id, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin-organization-requests'] });
      queryClient.invalidateQueries({ queryKey: ['admin-pending-organization-requests'] });
      queryClient.invalidateQueries({ queryKey: ['admin-organizations'] });
      queryClient.invalidateQueries({ queryKey: ['admin-organization-statistics'] });
      queryClient.invalidateQueries({ queryKey: ['admin-organization-request-statistics'] });
    },
  });
};

export const useAdminRejectOrganizationRequest = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: RejectOrganizationRequestRequest }) => 
      apiClient.adminRejectOrganizationRequest(id, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['admin-organization-requests'] });
      queryClient.invalidateQueries({ queryKey: ['admin-pending-organization-requests'] });
      queryClient.invalidateQueries({ queryKey: ['admin-organization-request-statistics'] });
    },
  });
};

// Aliases for shorter names
export const useAdminApproveRequest = useAdminApproveOrganizationRequest;
export const useAdminRejectRequest = useAdminRejectOrganizationRequest;