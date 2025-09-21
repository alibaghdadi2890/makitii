import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useCallback, useRef } from 'react';
import { apiClient } from '@/lib/api-client';
import { useSessionStore } from '@/stores/session-store';
import { useAuthStore } from '@/stores/auth-store';
import type { TrackAdViewRequest } from '@/types';

interface UseTrackViewOptions {
  debounceMs?: number;
  includeAnalytics?: boolean;
  onSuccess?: () => void;
  onError?: (error: string) => void;
}

export function useTrackView(options: UseTrackViewOptions = {}) {
  const {
    debounceMs = 1000,
    includeAnalytics = true,
    onSuccess,
    onError,
  } = options;
  
  const queryClient = useQueryClient();
  const { isAuthenticated } = useAuthStore();
  const sessionStore = useSessionStore();
  const debounceTimerRef = useRef<NodeJS.Timeout | null>(null);
  const trackedAdsRef = useRef<Set<string>>(new Set());

  const trackViewMutation = useMutation({
    mutationFn: async ({ adId, trackingData }: { adId: string; trackingData?: TrackAdViewRequest }) => {
      const response = await apiClient.trackAdView(adId, trackingData);
      return response;
    },
    onSuccess: (data, variables) => {
      // Update cached ad data with optimistic view count increment
      queryClient.setQueryData(['ad', variables.adId], (oldData: unknown) => {
        if (oldData && typeof oldData === 'object' && 'viewsCount' in oldData) {
          const adData = oldData as { viewsCount: number };
          return {
            ...oldData,
            viewsCount: adData.viewsCount + 1,
          };
        }
        return oldData;
      });

      // Also update slug-based query if it exists
      queryClient.invalidateQueries({ 
        queryKey: ['ad', 'slug'],
        exact: false,
      });

      onSuccess?.();
    },
    onError: (error: Error) => {
      console.warn('🔍 View tracking failed:', error);
      onError?.(error.message || 'Failed to track view');
    },
  });

  const trackView = useCallback(
    (adId: string, options?: { immediate?: boolean; includeAnalytics?: boolean }) => {
      const { immediate = false, includeAnalytics: includeAnalyticsOverride = includeAnalytics } = options || {};

      // Prevent duplicate tracking for the same ad in this session
      if (trackedAdsRef.current.has(adId)) {
        console.debug('🔍 Ad view already tracked in this session:', adId);
        return;
      }

      // Clear existing debounce timer
      if (debounceTimerRef.current) {
        clearTimeout(debounceTimerRef.current);
      }

      const executeTracking = () => {
        trackedAdsRef.current.add(adId);

        let trackingData: TrackAdViewRequest | undefined;

        // Include analytics data if requested and for anonymous users
        if (includeAnalyticsOverride && !isAuthenticated) {
          // Ensure session is initialized before getting data
          sessionStore.initializeSession();
          const sessionData = sessionStore.getSessionData();
          
          // Only include tracking data if session is valid
          if (sessionData.sessionToken) {
            trackingData = {
              sessionToken: sessionData.sessionToken,
              dwellTimeSeconds: sessionData.dwellTimeSeconds,
              referrerUrl: sessionData.referrerUrl,
              pageUrl: sessionData.pageUrl,
              userAgent: sessionData.userAgent,
            };
          }
        }

        console.debug('🔍 Tracking view for ad:', adId, { 
          isAuthenticated, 
          includeAnalytics: includeAnalyticsOverride,
          hasTrackingData: !!trackingData 
        });

        trackViewMutation.mutate({ adId, trackingData });
      };

      if (immediate) {
        executeTracking();
      } else {
        // Debounce the tracking to prevent rapid-fire requests
        debounceTimerRef.current = setTimeout(executeTracking, debounceMs);
      }
    },
    [trackViewMutation, debounceMs, includeAnalytics, isAuthenticated, sessionStore]
  );

  const trackViewImmediate = useCallback(
    (adId: string, includeAnalytics = true) => {
      trackView(adId, { immediate: true, includeAnalytics });
    },
    [trackView]
  );

  const clearTrackedAds = useCallback(() => {
    trackedAdsRef.current.clear();
  }, []);

  return {
    trackView,
    trackViewImmediate,
    clearTrackedAds,
    isTracking: trackViewMutation.isPending,
    error: trackViewMutation.error?.message,
  };
}

// Hook specifically for automatic view tracking on page load
export function useAutoTrackView(adId: string | undefined, options?: UseTrackViewOptions) {
  const { trackViewImmediate } = useTrackView(options);

  const trackViewOnce = useCallback(() => {
    if (adId) {
      trackViewImmediate(adId);
    }
  }, [adId, trackViewImmediate]);

  return {
    trackViewOnce,
  };
}