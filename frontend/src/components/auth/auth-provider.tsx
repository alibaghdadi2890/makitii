'use client';

/**
 * Authentication provider component
 * Initializes authentication state and provides auth context
 */

import { useEffect } from 'react';
import { useRouter, usePathname } from 'next/navigation';
import { useAuthInit } from '@/hooks/use-auth-init';
import { useAuthStore } from '@/stores/auth-store';
import { initializeAnonymousSession } from '@/stores/session-store';

interface AuthProviderProps {
  children: React.ReactNode;
}

export function AuthProvider({ children }: AuthProviderProps) {
  const router = useRouter();
  const pathname = usePathname();
  const { isLoginCompleting } = useAuthStore();
  
  // Initialize authentication
  useAuthInit();

  // Initialize anonymous session for analytics
  useEffect(() => {
    const cleanup = initializeAnonymousSession();
    return cleanup;
  }, []);

  // Handle auth redirect events from API client
  useEffect(() => {
    const handleAuthRedirect = (event: CustomEvent) => {
      const { redirectTo } = event.detail;
      
      // Don't redirect if login is currently completing (race condition prevention)
      if (isLoginCompleting) {
        console.log('🛡️ AuthProvider: Ignoring redirect during login completion');
        return;
      }
      
      // Additional check for login completion flag in localStorage
      const isLoginCompletingFlag = typeof window !== 'undefined' && 
        localStorage.getItem('makitii_login_completing') === 'true';
      
      if (isLoginCompletingFlag) {
        console.log('🛡️ AuthProvider: Ignoring redirect - login completion flag is set');
        return;
      }
      
      // Don't redirect if we're already on login page
      if (pathname.startsWith('/auth/login')) {
        console.log('🛡️ AuthProvider: Already on login page, ignoring redirect');
        return;
      }
      
      console.log('🛡️ AuthProvider: Handling auth redirect to login from:', redirectTo);
      const loginUrl = `/auth/login?redirectTo=${encodeURIComponent(redirectTo)}`;
      router.push(loginUrl);
    };

    // Listen for auth redirect events
    window.addEventListener('auth-redirect-needed', handleAuthRedirect as EventListener);
    
    return () => {
      window.removeEventListener('auth-redirect-needed', handleAuthRedirect as EventListener);
    };
  }, [router, pathname, isLoginCompleting]);

  return <>{children}</>;
}