/**
 * Authentication initialization hook
 * Handles token validation, user data loading, and periodic auth status checks
 */

import { useEffect, useRef } from 'react';
import { useAuthStore } from '@/stores/auth-store';
import { tokenManager } from '@/utils/token-manager';

export function useAuthInit() {
  const { 
    loadUserFromStorage, 
    checkAuthStatus, 
    refreshUserData,
    isAuthenticated,
    isLoading,
    isLoginCompleting
  } = useAuthStore();
  
  const hasInitialized = useRef(false);
  const lastRefreshTime = useRef(0);

  // Initial auth setup - only run once on mount
  useEffect(() => {
    if (hasInitialized.current) return;
  
    console.log('🔄 AuthInit: Starting initial authentication setup');
    
    // Load user from storage if available (synchronous)
    console.log('🔄 AuthInit: Loading user from storage...');
    loadUserFromStorage();
    
    // Check if token is still valid (synchronous)
    console.log('🔄 AuthInit: Checking auth status...');
    checkAuthStatus();
    
    hasInitialized.current = true;
    console.log('🔄 AuthInit: Initial authentication setup complete');
  }, [loadUserFromStorage, checkAuthStatus]);

  // Separate effect for user data refresh - only when auth state stabilizes
  useEffect(() => {
    // Skip if login is in progress or completing
    if (isLoading || isLoginCompleting) {
      console.log('🔄 AuthInit: Skipping refresh - login in progress/completing');
      return;
    }

    // Skip if not authenticated or user data was just refreshed
    if (!isAuthenticated || !tokenManager.isAuthenticated()) {
      return;
    }
    
    const now = Date.now();
    // Don't refresh too frequently (minimum 10 seconds between refreshes)
    if (now - lastRefreshTime.current < 10000) {
      console.log('🔄 AuthInit: Skipping refresh - too soon since last refresh');
      return;
    }

    console.log('🔄 AuthInit: Auth state is stable, scheduling user data refresh...');
    
    // Longer delay to ensure login process is fully complete
    const refreshTimer = setTimeout(async () => {
      console.log('🔄 AuthInit: Executing delayed user data refresh');
      lastRefreshTime.current = Date.now();
      await refreshUserData();
    }, 2000); // 2 second delay to ensure tokens are fully set
    
    return () => {
      clearTimeout(refreshTimer);
    };
  }, [isAuthenticated, isLoading, isLoginCompleting, refreshUserData]);

  // Periodic checks and refreshes - more conservative timing
  useEffect(() => {
    // Set up periodic auth status check (every 10 minutes)
    const authCheckInterval = setInterval(() => {
      if (!isLoading && !isLoginCompleting && hasInitialized.current) {
        checkAuthStatus();
      }
    }, 10 * 60 * 1000);

    // Set up periodic user data refresh (every 30 minutes) if authenticated
    const userRefreshInterval = setInterval(() => {
      if (isAuthenticated && !isLoading && !isLoginCompleting && hasInitialized.current) {
        const now = Date.now();
        if (now - lastRefreshTime.current >= 30 * 60 * 1000) {
          lastRefreshTime.current = now;
          refreshUserData();
        }
      }
    }, 30 * 60 * 1000);

    return () => {
      clearInterval(authCheckInterval);
      clearInterval(userRefreshInterval);
    };
  }, [checkAuthStatus, refreshUserData, isAuthenticated, isLoading, isLoginCompleting]);

  // Handle visibility change - refresh data when tab becomes visible
  useEffect(() => {
    const handleVisibilityChange = () => {
      if (!document.hidden && isAuthenticated && !isLoading && !isLoginCompleting && hasInitialized.current) {
        const now = Date.now();
        // Only refresh if it's been at least 30 seconds since last refresh
        if (now - lastRefreshTime.current >= 30000) {
          checkAuthStatus();
          // Delay refresh to avoid conflicts with ongoing operations
          setTimeout(() => {
            lastRefreshTime.current = Date.now();
            refreshUserData();
          }, 1000);
        }
      }
    };

    document.addEventListener('visibilitychange', handleVisibilityChange);
    
    return () => {
      document.removeEventListener('visibilitychange', handleVisibilityChange);
    };
  }, [checkAuthStatus, refreshUserData, isAuthenticated, isLoading, isLoginCompleting]);

  // Handle window focus - check auth status when window regains focus
  useEffect(() => {
    const handleWindowFocus = () => {
      if (isAuthenticated && !isLoading && !isLoginCompleting && hasInitialized.current) {
        const now = Date.now();
        // Only check auth status if it's been at least 5 seconds since last refresh
        if (now - lastRefreshTime.current >= 5000) {
          checkAuthStatus();
        }
      }
    };

    window.addEventListener('focus', handleWindowFocus);
    
    return () => {
      window.removeEventListener('focus', handleWindowFocus);
    };
  }, [checkAuthStatus, isAuthenticated, isLoading, isLoginCompleting]);
}