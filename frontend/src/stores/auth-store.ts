import { create } from 'zustand';
import { persist } from 'zustand/middleware';
import type { QueryClient } from '@tanstack/react-query';
import type { UserProfile, LoginRequest, RegisterRequest, LoginResponse, LogoutRequest } from '@/types';
import { apiClient } from '@/lib/api-client';
import { API_ENDPOINTS } from '@/config';
import { authStorage } from '@/utils/secure-storage';
import { tokenManager } from '@/utils/token-manager';

interface AuthState {
  user: UserProfile | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  error: string | null;
  isLoginCompleting: boolean;
}

interface AuthActions {
  login: (credentials: LoginRequest) => Promise<{ success: boolean; error?: string }>;
  register: (userData: RegisterRequest) => Promise<{ success: boolean; error?: string }>;
  logout: (queryClient?: QueryClient) => Promise<void>;
  clearError: () => void;
  loadUserFromStorage: () => void;
  updateUser: (user: Partial<UserProfile>) => void;
  refreshUserData: () => Promise<void>;
  checkAuthStatus: () => void;
}

export const useAuthStore = create<AuthState & AuthActions>()(
  persist(
    (set, get) => ({
      // State
      user: null,
      isAuthenticated: false,
      isLoading: false,
      error: null,
      isLoginCompleting: false,

      // Actions
      login: async (credentials: LoginRequest) => {
        console.log('🏪 AuthStore: Login started for:', credentials.email);
        set({ isLoading: true, error: null, isLoginCompleting: true });
        
        // Set login completion flag in localStorage for API client
        if (typeof window !== 'undefined') {
          localStorage.setItem('makitii_login_completing', 'true');
        }

        try {
          console.log('🏪 AuthStore: Calling API...');
          const response = await apiClient.post<LoginResponse>(API_ENDPOINTS.AUTH.LOGIN, credentials);
          console.log('🏪 AuthStore: API response:', { success: response.success, hasData: !!response.data });

          if (response.success && response.data) {
            const { accessToken, refreshToken, user, expiresIn } = response.data;
            console.log('🏪 AuthStore: Processing successful login', { 
              hasToken: !!accessToken, 
              hasUser: !!user, 
              userEmail: user?.email,
              expiresIn 
            });
            
            // Store tokens using secure storage
            console.log('🏪 AuthStore: Setting auth tokens...');
            apiClient.setAuthTokens(accessToken, refreshToken, expiresIn);
            
            // Store user profile
            console.log('🏪 AuthStore: Setting user profile...');
            authStorage.setUserProfile(user);
            
            // Set user role in cookie for middleware
            if (typeof window !== 'undefined') {
              console.log('🏪 AuthStore: Setting cookies...', { role: user.role || 'user' });
              const isSecure = window.location.protocol === 'https:';
              console.log('🏪 AuthStore: Cookie security settings:', { isSecure, protocol: window.location.protocol });
              
              document.cookie = `makitii_user_role=${user.role || 'user'}; path=/; ${isSecure ? 'secure;' : ''} samesite=strict`;
              document.cookie = `makitii_auth_token=${accessToken}; path=/; ${isSecure ? 'secure;' : ''} samesite=strict; max-age=${expiresIn || 86400}`;
              
              console.log('🏪 AuthStore: Cookies set, checking if readable:', {
                authToken: document.cookie.includes('makitii_auth_token'),
                userRole: document.cookie.includes('makitii_user_role')
              });
            }

            console.log('🏪 AuthStore: Updating store state...');
            set({
              user,
              isAuthenticated: true,
              isLoading: false,
              error: null,
              isLoginCompleting: false,
            });

            // Clear login completion flag after a delay
            setTimeout(() => {
              console.log('🏪 AuthStore: Login completion delay finished, clearing flag');
              if (typeof window !== 'undefined') {
                localStorage.removeItem('makitii_login_completing');
              }
            }, 3000); // 3 second delay to ensure navigation and auth state are stable

            console.log('🏪 AuthStore: Login completed successfully');
            return { success: true };
          } else {
            console.log('🏪 AuthStore: Login failed - no data or not successful', response);
            // Clear login completion flag on failure
            if (typeof window !== 'undefined') {
              localStorage.removeItem('makitii_login_completing');
            }
            
            set({
              isLoading: false,
              error: response.error || 'Login failed',
              isLoginCompleting: false,
            });
            return { success: false, error: response.error || 'Login failed' };
          }
        } catch (error: unknown) {
          const errorMessage = error instanceof Error ? error.message : 'Login failed';
          console.error('🏪 AuthStore: Login error caught:', error);
          
          // Clear login completion flag on error
          if (typeof window !== 'undefined') {
            localStorage.removeItem('makitii_login_completing');
          }
          
          set({
            isLoading: false,
            error: errorMessage,
            isLoginCompleting: false,
          });
          return { success: false, error: errorMessage };
        }
      },

      register: async (userData: RegisterRequest) => {
        set({ isLoading: true, error: null });

        try {
          const response = await apiClient.post<UserProfile>(API_ENDPOINTS.AUTH.REGISTER, userData);

          if (response.success && response.data) {
            set({
              isLoading: false,
              error: null,
            });

            return { success: true };
          } else {
            set({
              isLoading: false,
              error: response.error || 'Registration failed',
            });
            return { success: false, error: response.error || 'Registration failed' };
          }
        } catch (error: unknown) {
          const errorMessage = error instanceof Error ? error.message : 'Registration failed';
          set({
            isLoading: false,
            error: errorMessage,
          });
          return { success: false, error: errorMessage };
        }
      },

      logout: async (queryClient?: QueryClient) => {
        try {
          // Get the refresh token for logout
          const refreshToken = authStorage.getRefreshToken();
          
          if (refreshToken) {
            // Call logout endpoint to invalidate server-side session
            const logoutRequest: LogoutRequest = { refreshToken };
            await apiClient.post(API_ENDPOINTS.AUTH.LOGOUT, logoutRequest);
          } else {
            console.warn('No refresh token found for logout');
          }
        } catch (error) {
          console.warn('Logout endpoint failed:', error);
        } finally {
          // Clear React Query cache to prevent data leakage between users
          if (queryClient) {
            queryClient.clear();
            console.log('🧹 Cleared React Query cache on logout');
          } else {
            console.warn('⚠️ QueryClient not provided to logout - cached data may persist');
          }
          
          // Clear client-side auth data regardless
          apiClient.clearAuthData();
          authStorage.clear();
          
          // Clear auth cookies and login completion flag
          if (typeof window !== 'undefined') {
            document.cookie = 'makitii_user_role=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;';
            document.cookie = 'makitii_auth_token=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;';
            localStorage.removeItem('makitii_login_completing');
          }

          set({
            user: null,
            isAuthenticated: false,
            error: null,
          });
        }
      },

      clearError: () => {
        set({ error: null });
      },

      loadUserFromStorage: () => {
        if (typeof window !== 'undefined') {
          const storedUser = authStorage.getUserProfile();
          const isAuthenticated = tokenManager.isAuthenticated();
          
          console.log('🏪 AuthStore: Loading from storage', { 
            hasStoredUser: !!storedUser, 
            isAuthenticated,
            storedUserRole: storedUser?.role 
          });
          
          if (storedUser && isAuthenticated) {
            console.log('🏪 AuthStore: Restoring authenticated user from storage');
            set({
              user: storedUser,
              isAuthenticated: true,
            });
          } else {
            console.log('🏪 AuthStore: Clearing invalid stored data');
            // Clear invalid stored data
            apiClient.clearAuthData();
            set({
              user: null,
              isAuthenticated: false,
            });
          }
        }
      },

      updateUser: (updatedUser: Partial<UserProfile>) => {
        const { user } = get();
        if (user) {
          const newUser = { ...user, ...updatedUser };
          set({ user: newUser });
          
          // Update secure storage
          authStorage.setUserProfile(newUser);
        }
      },

      refreshUserData: async () => {
        console.log('🏪 AuthStore: refreshUserData called');
        if (!tokenManager.isAuthenticated()) {
          console.log('🏪 AuthStore: Not authenticated, skipping refresh');
          return;
        }

        // Don't refresh if login is in progress or completing
        const state = get();
        if (state.isLoading || state.isLoginCompleting) {
          console.log('🏪 AuthStore: Login in progress/completing, skipping refresh');
          return;
        }

        try {
          console.log('🏪 AuthStore: Making profile API call...');
          const response = await apiClient.get<UserProfile>(API_ENDPOINTS.USERS.PROFILE);
          if (response.success && response.data) {
            console.log('🏪 AuthStore: Profile refresh successful');
            const { updateUser } = get();
            updateUser(response.data);
          } else {
            console.log('🏪 AuthStore: Profile refresh failed:', response.error);
            // Only handle explicit 401 auth errors, not other API errors during refresh
            // And only if we're not in the middle of login completion
            if ((response.error?.includes('401') || response.error?.includes('unauthorized')) && !state.isLoginCompleting) {
              console.log('🏪 AuthStore: Auth error during refresh, clearing state');
              const { logout } = get();
              await logout();
            }
          }
        } catch (error) {
          console.warn('🏪 AuthStore: Failed to refresh user data:', error);
          // Don't auto-logout on network or other errors, only on auth errors
        }
      },

      checkAuthStatus: () => {
        const isAuthenticated = tokenManager.isAuthenticated();
        const { user } = get();
        
        console.log('🏪 AuthStore: checkAuthStatus called', { 
          tokenManagerAuth: isAuthenticated,
          hasUser: !!user,
          userEmail: user?.email
        });
        
        if (!isAuthenticated && user) {
          console.log('🏪 AuthStore: Token invalid but user exists, clearing user');
          // User was logged in but token is now invalid
          set({
            user: null,
            isAuthenticated: false,
            error: null,
          });
        } else if (isAuthenticated && !user) {
          console.log('🏪 AuthStore: Token valid but no user, loading from storage');
          // Token is valid but no user data, try to load from storage
          const { loadUserFromStorage } = get();
          loadUserFromStorage();
        } else {
          console.log('🏪 AuthStore: Auth status consistent', { isAuthenticated, hasUser: !!user });
          // Update the store's isAuthenticated to match token manager
          set({ isAuthenticated });
        }
      },
    }),
    {
      name: 'auth-storage',
      partialize: (state) => ({
        user: state.user,
        isAuthenticated: state.isAuthenticated,
      }),
    }
  )
);