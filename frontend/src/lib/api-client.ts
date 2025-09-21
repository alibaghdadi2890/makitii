import axios, { AxiosInstance, AxiosResponse, AxiosRequestConfig, InternalAxiosRequestConfig } from 'axios';
import { API_CONFIG, API_ENDPOINTS } from '@/config';
import { tokenManager } from '@/utils/token-manager';
import { authStorage } from '@/utils/secure-storage';
import type { 
  ApiResponse, 
  TrackAdViewRequest, 
  TrackAdViewResponse,
  Organization,
  OrganizationRequest,
  CreateOrganizationRequestRequest,
  CreateOrganizationRequest,
  UpdateOrganizationRequest,
  AddMemberRequest,
  ApproveOrganizationRequestRequest,
  RejectOrganizationRequestRequest,
  OrganizationMember,
  PaginatedResponse
} from '@/types';

class ApiClient {
  private client: AxiosInstance;
  private adminClient: AxiosInstance;

  constructor() {
    // User API client
    this.client = axios.create({
      baseURL: API_CONFIG.BASE_URL,
      timeout: API_CONFIG.TIMEOUT,
      headers: {
        'Content-Type': 'application/json',
      },
    });

    // Admin API client
    this.adminClient = axios.create({
      baseURL: API_CONFIG.BASE_URL,
      timeout: API_CONFIG.TIMEOUT,
      headers: {
        'Content-Type': 'application/json',
      },
    });

    this.setupInterceptors();
  }

  private setupInterceptors() {
    // Request interceptor to add auth token
    const requestInterceptor = async (config: InternalAxiosRequestConfig) => {
      console.log('🔐 Request interceptor for:', config.url);
      const token = await tokenManager.getValidToken();
      console.log('🔐 Token obtained:', !!token, token ? `${token.substring(0, 20)}...` : 'none');
      
      if (token && config.headers) {
        config.headers.Authorization = `Bearer ${token}`;
        console.log('🔐 Authorization header added');
        
        // Add CSRF token if available
        const csrfToken = authStorage.getItem('csrf_token');
        if (csrfToken) {
          config.headers['X-CSRF-Token'] = csrfToken;
        }
      } else {
        console.log('🔐 No token available or no headers');
      }
      return config;
    };

    // Response interceptor to handle errors
    const responseInterceptor = (response: AxiosResponse) => response;
    
    const errorInterceptor = async (error: unknown) => {
      if (axios.isAxiosError(error)) {
        const status = error.response?.status;
        const url = error.config?.url || '';
        
        // Handle 401 Unauthorized
        if (status === 401) {
          const isRefreshEndpoint = url.includes('/auth/refresh');
          const isProfileEndpoint = url.includes('/user/profile');
          
          if (!isRefreshEndpoint) {
            // Try to refresh token first, but only if we haven't already tried
            const hasRetryAttempt = error.config._retryAttempt;
            if (!hasRetryAttempt) {
              try {
                console.log('🔌 API Client: 401 error, attempting token refresh...');
                const newToken = await tokenManager.refreshToken();
                if (newToken && error.config) {
                  // Mark this request as a retry attempt to prevent infinite loops
                  error.config._retryAttempt = true;
                  error.config.headers.Authorization = `Bearer ${newToken}`;
                  console.log('🔌 API Client: Retrying request with new token');
                  return axios.request(error.config);
                }
              } catch (refreshError) {
                console.error('Token refresh failed:', refreshError);
              }
            } else {
              console.log('🔌 API Client: Already retried request, not attempting refresh again');
            }
          }
          
          // Check if this might be a temporary auth issue during login completion
          if (typeof window !== 'undefined' && isProfileEndpoint) {
            // Check if we have fresh cookies that might indicate login just completed
            const hasAuthCookie = document.cookie.includes('makitii_auth_token');
            const currentPath = window.location.pathname;
            
            // Additional check: see if there's a login completion flag in localStorage
            const isLoginCompleting = localStorage.getItem('makitii_login_completing') === 'true';
            
            if ((hasAuthCookie || isLoginCompleting) && !currentPath.startsWith('/auth/login')) {
              console.log('🔌 API Client: 401 on profile but auth cookie/login flag exists, might be temporary - not redirecting');
              return Promise.reject(error); // Let the calling code handle this
            }
          }
          
          // If refresh failed or this is a refresh endpoint, clear auth and redirect
          console.log('🔌 API Client: Token refresh failed, clearing tokens');
          tokenManager.clearTokens();
          
          if (typeof window !== 'undefined') {
            const currentPath = window.location.pathname;
            
            // Don't redirect if we're already on the login page (prevents loops)
            if (!currentPath.startsWith('/auth/login')) {
              console.log('🔌 API Client: Need to redirect to login from:', currentPath);
              
              // Use a custom event to notify the app instead of direct redirect
              // This prevents page reloads during login flows
              const redirectEvent = new CustomEvent('auth-redirect-needed', {
                detail: { redirectTo: currentPath }
              });
              window.dispatchEvent(redirectEvent);
              
              // Fallback to direct redirect after a short delay (for completed login flows)
              setTimeout(() => {
                if (window.location.pathname === currentPath) {
                  const loginUrl = `/auth/login?redirectTo=${encodeURIComponent(currentPath)}`;
                  window.location.href = loginUrl;
                }
              }, 1000);
            } else {
              console.log('🔌 API Client: Already on login page, not redirecting');
            }
          }
        }
        
        // Handle 403 Forbidden (insufficient permissions)
        if (status === 403) {
          if (typeof window !== 'undefined') {
            // Redirect to access denied page or dashboard
            window.location.href = '/dashboard';
          }
        }
      }
      return Promise.reject(error);
    };

    // Apply interceptors to both clients
    this.client.interceptors.request.use(requestInterceptor);
    this.client.interceptors.response.use(responseInterceptor, errorInterceptor);
    
    this.adminClient.interceptors.request.use(requestInterceptor);
    this.adminClient.interceptors.response.use(responseInterceptor, errorInterceptor);
  }

  // Authentication methods
  public setAuthTokens(accessToken: string, refreshToken?: string, expiresIn?: number): void {
    tokenManager.setTokens({
      accessToken,
      refreshToken,
      expiresIn,
      tokenType: 'Bearer'
    });
  }

  public clearAuthData(): void {
    tokenManager.clearTokens();
    authStorage.removeItem('makitii_user_profile');
  }

  public isAuthenticated(): boolean {
    return tokenManager.isAuthenticated();
  }

  // Generic API methods
  public async get<T = unknown>(url: string, config?: AxiosRequestConfig): Promise<ApiResponse<T>> {
    console.log('🌐 API Client GET:', url);
    try {
      const response = await this.client.get<T>(url, config);
      console.log('🌐 API Client GET success:', url, 'Status:', response.status);
      return {
        data: response.data,
        success: true,
      };
    } catch (error: unknown) {
      console.error('🌐 API Client GET error:', url, error);
      const errorMessage = axios.isAxiosError(error) 
        ? error.response?.data?.message || error.message || 'An error occurred'
        : 'An error occurred';
      console.error('🌐 API Client GET error message:', errorMessage);
      return {
        error: errorMessage,
        success: false,
      };
    }
  }

  public async post<T = unknown>(url: string, data?: unknown, config?: AxiosRequestConfig): Promise<ApiResponse<T>> {
    try {
      const response = await this.client.post<T>(url, data, config);
      return {
        data: response.data,
        success: true,
      };
    } catch (error: unknown) {
      const errorMessage = axios.isAxiosError(error) 
        ? error.response?.data?.message || error.message || 'An error occurred'
        : 'An error occurred';
      return {
        error: errorMessage,
        success: false,
      };
    }
  }

  public async put<T = unknown>(url: string, data?: unknown, config?: AxiosRequestConfig): Promise<ApiResponse<T>> {
    try {
      const response = await this.client.put<T>(url, data, config);
      return {
        data: response.data,
        success: true,
      };
    } catch (error: unknown) {
      const errorMessage = axios.isAxiosError(error) 
        ? error.response?.data?.message || error.message || 'An error occurred'
        : 'An error occurred';
      return {
        error: errorMessage,
        success: false,
      };
    }
  }

  public async delete<T = unknown>(url: string, config?: AxiosRequestConfig): Promise<ApiResponse<T>> {
    try {
      const response = await this.client.delete<T>(url, config);
      return {
        data: response.data,
        success: true,
      };
    } catch (error: unknown) {
      const errorMessage = axios.isAxiosError(error) 
        ? error.response?.data?.message || error.message || 'An error occurred'
        : 'An error occurred';
      return {
        error: errorMessage,
        success: false,
      };
    }
  }

  // File upload method
  public async uploadFile<T = unknown>(url: string, file: File, config?: AxiosRequestConfig): Promise<ApiResponse<T>> {
    try {
      const formData = new FormData();
      formData.append('file', file);

      const response = await this.client.post<T>(url, formData, {
        ...config,
        headers: {
          'Content-Type': 'multipart/form-data',
          ...config?.headers,
        },
      });

      return {
        data: response.data,
        success: true,
      };
    } catch (error: unknown) {
      const errorMessage = axios.isAxiosError(error) 
        ? error.response?.data?.message || error.message || 'Upload failed'
        : 'Upload failed';
      return {
        error: errorMessage,
        success: false,
      };
    }
  }

  // View tracking method
  public async trackAdView(adId: string, trackingData?: TrackAdViewRequest): Promise<ApiResponse<TrackAdViewResponse>> {
    const url = API_ENDPOINTS.ADS.TRACK_VIEW(adId);
    
    // If no tracking data provided, send empty request for simple view increment
    const payload = trackingData || {};
    
    try {
      const response = await this.client.post<TrackAdViewResponse>(url, payload);
      return {
        data: response.data,
        success: true,
      };
    } catch (error: unknown) {
      const errorMessage = axios.isAxiosError(error) 
        ? error.response?.data?.message || error.message || 'Failed to track view'
        : 'Failed to track view';
      
      // Don't throw error for view tracking failures - just log and return failure
      console.warn('🔍 View tracking failed:', errorMessage);
      
      return {
        error: errorMessage,
        success: false,
      };
    }
  }

  // Admin API methods (using adminClient)
  public async adminGet<T = unknown>(url: string, config?: AxiosRequestConfig): Promise<ApiResponse<T>> {
    try {
      const response = await this.adminClient.get<T>(url, config);
      return {
        data: response.data,
        success: true,
      };
    } catch (error: unknown) {
      const errorMessage = axios.isAxiosError(error) 
        ? error.response?.data?.message || error.message || 'An error occurred'
        : 'An error occurred';
      return {
        error: errorMessage,
        success: false,
      };
    }
  }

  public async adminPost<T = unknown>(url: string, data?: unknown, config?: AxiosRequestConfig): Promise<ApiResponse<T>> {
    try {
      const response = await this.adminClient.post<T>(url, data, config);
      return {
        data: response.data,
        success: true,
      };
    } catch (error: unknown) {
      const errorMessage = axios.isAxiosError(error) 
        ? error.response?.data?.message || error.message || 'An error occurred'
        : 'An error occurred';
      return {
        error: errorMessage,
        success: false,
      };
    }
  }

  public async adminPut<T = unknown>(url: string, data?: unknown, config?: AxiosRequestConfig): Promise<ApiResponse<T>> {
    try {
      const response = await this.adminClient.put<T>(url, data, config);
      return {
        data: response.data,
        success: true,
      };
    } catch (error: unknown) {
      const errorMessage = axios.isAxiosError(error) 
        ? error.response?.data?.message || error.message || 'An error occurred'
        : 'An error occurred';
      return {
        error: errorMessage,
        success: false,
      };
    }
  }

  public async adminDelete<T = unknown>(url: string, config?: AxiosRequestConfig): Promise<ApiResponse<T>> {
    try {
      const response = await this.adminClient.delete<T>(url, config);
      return {
        data: response.data,
        success: true,
      };
    } catch (error: unknown) {
      const errorMessage = axios.isAxiosError(error) 
        ? error.response?.data?.message || error.message || 'An error occurred'
        : 'An error occurred';
      return {
        error: errorMessage,
        success: false,
      };
    }
  }

  // Organization methods (User API)
  public async getOrganization(id: string): Promise<ApiResponse<Organization>> {
    return this.get<Organization>(`/api/organizations/${id}`);
  }

  public async getOrganizationAds(id: string, page = 1, limit = 20): Promise<ApiResponse<PaginatedResponse<import('@/types').Ad>>> {
    return this.get<PaginatedResponse<import('@/types').Ad>>(`/api/organizations/${id}/ads?page=${page}&limit=${limit}`);
  }

  public async submitOrganizationRequest(data: CreateOrganizationRequestRequest): Promise<ApiResponse<OrganizationRequest>> {
    return this.post<OrganizationRequest>('/api/organizations/requests', data);
  }

  public async getMyOrganizationRequest(): Promise<ApiResponse<OrganizationRequest>> {
    return this.get<OrganizationRequest>('/api/organizations/my-request');
  }

  public async getMyOrganizations(): Promise<ApiResponse<Organization[]>> {
    return this.get<Organization[]>('/api/organizations/my-organizations');
  }

  public async getOrganizationMembers(id: string): Promise<ApiResponse<OrganizationMember[]>> {
    return this.get<OrganizationMember[]>(`/api/organizations/${id}/members`);
  }

  public async updateMyOrganization(id: string, data: UpdateOrganizationRequest): Promise<ApiResponse<Organization>> {
    return this.put<Organization>(`/api/organizations/${id}`, data);
  }

  // Admin Organization methods (Admin API)
  public async adminGetOrganizations(params?: {
    page?: number;
    limit?: number;
    search?: string;
    status?: string;
    city?: string;
    country?: string;
    sortBy?: string;
    sortOrder?: string;
  }): Promise<ApiResponse<PaginatedResponse<Organization>>> {
    const queryParams = new URLSearchParams();
    if (params) {
      Object.entries(params).forEach(([key, value]) => {
        if (value !== undefined) {
          queryParams.append(key, value.toString());
        }
      });
    }
    return this.adminGet<PaginatedResponse<Organization>>(`/admin/organizations?${queryParams.toString()}`);
  }

  public async adminGetOrganization(id: string): Promise<ApiResponse<Organization>> {
    return this.adminGet<Organization>(`/admin/organizations/${id}`);
  }

  public async adminCreateOrganization(data: CreateOrganizationRequest): Promise<ApiResponse<Organization>> {
    return this.adminPost<Organization>('/admin/organizations', data);
  }

  public async adminUpdateOrganization(id: string, data: UpdateOrganizationRequest): Promise<ApiResponse<Organization>> {
    return this.adminPut<Organization>(`/admin/organizations/${id}`, data);
  }

  public async adminDeleteOrganization(id: string): Promise<ApiResponse<void>> {
    return this.adminDelete<void>(`/admin/organizations/${id}`);
  }

  public async adminGetOrganizationMembers(id: string): Promise<ApiResponse<OrganizationMember[]>> {
    return this.adminGet<OrganizationMember[]>(`/admin/organizations/${id}/members`);
  }

  public async adminAddOrganizationMember(id: string, data: AddMemberRequest): Promise<ApiResponse<OrganizationMember>> {
    return this.adminPost<OrganizationMember>(`/admin/organizations/${id}/members`, data);
  }

  public async adminUpdateMemberRole(organizationId: string, userId: string, role: string): Promise<ApiResponse<OrganizationMember>> {
    return this.adminPut<OrganizationMember>(`/admin/organizations/${organizationId}/members/${userId}/role`, { role });
  }

  public async adminRemoveOrganizationMember(organizationId: string, userId: string): Promise<ApiResponse<void>> {
    return this.adminDelete<void>(`/admin/organizations/${organizationId}/members/${userId}`);
  }

  // Admin Organization Request methods
  public async adminGetOrganizationRequests(params?: {
    page?: number;
    limit?: number;
    search?: string;
    status?: string;
    fromDate?: string;
    toDate?: string;
    sortBy?: string;
    sortOrder?: string;
  }): Promise<ApiResponse<PaginatedResponse<OrganizationRequest>>> {
    const queryParams = new URLSearchParams();
    if (params) {
      Object.entries(params).forEach(([key, value]) => {
        if (value !== undefined) {
          queryParams.append(key, value.toString());
        }
      });
    }
    return this.adminGet<PaginatedResponse<OrganizationRequest>>(`/admin/organization-requests?${queryParams.toString()}`);
  }

  public async adminGetOrganizationRequest(id: string): Promise<ApiResponse<OrganizationRequest>> {
    return this.adminGet<OrganizationRequest>(`/admin/organization-requests/${id}`);
  }

  public async adminGetPendingOrganizationRequests(): Promise<ApiResponse<OrganizationRequest[]>> {
    return this.adminGet<OrganizationRequest[]>('/admin/organization-requests/pending');
  }

  public async adminApproveOrganizationRequest(id: string, data: ApproveOrganizationRequestRequest): Promise<ApiResponse<Organization>> {
    return this.adminPut<Organization>(`/admin/organization-requests/${id}/approve`, data);
  }

  public async adminRejectOrganizationRequest(id: string, data: RejectOrganizationRequestRequest): Promise<ApiResponse<OrganizationRequest>> {
    return this.adminPut<OrganizationRequest>(`/admin/organization-requests/${id}/reject`, data);
  }

  public async adminGetOrganizationStatistics(): Promise<ApiResponse<import('@/types').OrganizationStatistics>> {
    return this.adminGet<import('@/types').OrganizationStatistics>('/admin/organizations/statistics');
  }

  public async adminGetOrganizationRequestStatistics(): Promise<ApiResponse<import('@/types').OrganizationRequestStatistics>> {
    return this.adminGet<import('@/types').OrganizationRequestStatistics>('/admin/organization-requests/statistics');
  }
}

export const apiClient = new ApiClient();