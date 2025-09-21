import { create } from 'zustand';
import { persist } from 'zustand/middleware';
import { v4 as uuidv4 } from 'uuid';

interface SessionState {
  sessionToken: string | null;
  sessionStartTime: number | null;
  lastActivity: number | null;
  pageUrl: string | null;
  referrerUrl: string | null;
}

interface SessionActions {
  initializeSession: () => string;
  updateActivity: () => void;
  setPageUrl: (url: string) => void;
  setReferrerUrl: (url: string) => void;
  getSessionData: () => {
    sessionToken: string;
    dwellTimeSeconds?: number;
    referrerUrl?: string;
    pageUrl?: string;
    userAgent?: string;
  };
  clearSession: () => void;
}

export const useSessionStore = create<SessionState & SessionActions>()(
  persist(
    (set, get) => ({
      // State
      sessionToken: null,
      sessionStartTime: null,
      lastActivity: null,
      pageUrl: null,
      referrerUrl: null,

      // Actions
      initializeSession: () => {
        const state = get();
        
        // If session already exists and is recent (within 24 hours), reuse it
        const now = Date.now();
        const maxSessionAge = 24 * 60 * 60 * 1000; // 24 hours
        
        if (state.sessionToken && 
            state.sessionStartTime && 
            (now - state.sessionStartTime) < maxSessionAge) {
          return state.sessionToken;
        }
        
        // Create new session
        const newSessionToken = uuidv4();
        
        set({
          sessionToken: newSessionToken,
          sessionStartTime: now,
          lastActivity: now,
        });
        
        return newSessionToken;
      },

      updateActivity: () => {
        set({
          lastActivity: Date.now(),
        });
      },

      setPageUrl: (url: string) => {
        const state = get();
        // Only update if URL actually changed
        if (state.pageUrl !== url) {
          set({ pageUrl: url });
        }
      },

      setReferrerUrl: (url: string) => {
        const state = get();
        // Only update if referrer actually changed
        if (state.referrerUrl !== url) {
          set({ referrerUrl: url });
        }
      },

      getSessionData: () => {
        const state = get();
        const now = Date.now();
        
        // Don't auto-initialize here to prevent infinite loops
        // Session should be initialized externally
        if (!state.sessionToken) {
          console.warn('🔍 Session not initialized, call initializeSession() first');
          return {
            sessionToken: '',
            dwellTimeSeconds: undefined,
            referrerUrl: typeof document !== 'undefined' ? document.referrer : undefined,
            pageUrl: typeof window !== 'undefined' ? window.location.href : undefined,
            userAgent: typeof navigator !== 'undefined' ? navigator.userAgent : undefined,
          };
        }
        
        // Calculate dwell time if we have activity data
        const dwellTimeSeconds = state.lastActivity 
          ? Math.floor((now - state.lastActivity) / 1000)
          : undefined;

        return {
          sessionToken: state.sessionToken,
          dwellTimeSeconds,
          referrerUrl: state.referrerUrl || (typeof document !== 'undefined' ? document.referrer : undefined),
          pageUrl: state.pageUrl || (typeof window !== 'undefined' ? window.location.href : undefined),
          userAgent: typeof navigator !== 'undefined' ? navigator.userAgent : undefined,
        };
      },

      clearSession: () => {
        set({
          sessionToken: null,
          sessionStartTime: null,
          lastActivity: null,
          pageUrl: null,
          referrerUrl: null,
        });
      },
    }),
    {
      name: 'makitii-session-storage',
      // Only persist essential session data
      partialize: (state) => ({
        sessionToken: state.sessionToken,
        sessionStartTime: state.sessionStartTime,
        lastActivity: state.lastActivity,
      }),
    }
  )
);

// Utility function to initialize session on app start
export const initializeAnonymousSession = () => {
  if (typeof window !== 'undefined') {
    // Use a single reference to prevent multiple store calls
    const { initializeSession, setPageUrl, setReferrerUrl, updateActivity } = useSessionStore.getState();
    
    // Initialize session only once
    initializeSession();
    
    // Set initial page context
    setPageUrl(window.location.href);
    if (document.referrer) {
      setReferrerUrl(document.referrer);
    }
    
    // Simple activity tracking without frequent updates
    const handleVisibilityChange = () => {
      if (document.visibilityState === 'visible') {
        updateActivity();
      }
    };
    
    // Only track major navigation events to prevent spam
    const handleBeforeUnload = () => {
      updateActivity();
    };
    
    document.addEventListener('visibilitychange', handleVisibilityChange);
    window.addEventListener('beforeunload', handleBeforeUnload);
    
    return () => {
      document.removeEventListener('visibilitychange', handleVisibilityChange);
      window.removeEventListener('beforeunload', handleBeforeUnload);
    };
  }
};