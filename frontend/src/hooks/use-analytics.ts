import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/lib/api-client';
import { API_ENDPOINTS } from '@/config';
import type { AnalyticsOverview, AdsAnalytics, UsersAnalytics } from '@/types';

// Analytics hooks for admin dashboard

export function useAnalyticsOverview() {
  return useQuery({
    queryKey: ['analytics-overview'],
    queryFn: async () => {
      const response = await apiClient.adminGet<AnalyticsOverview>(
        API_ENDPOINTS.ADMIN.ANALYTICS.OVERVIEW
      );
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch analytics overview');
      }
      
      return response.data!;
    },
    refetchInterval: 5 * 60 * 1000, // Refetch every 5 minutes
  });
}

export function useAdsAnalytics(timeframe: 'week' | 'month' | 'year' = 'month') {
  return useQuery({
    queryKey: ['ads-analytics', timeframe],
    queryFn: async () => {
      const response = await apiClient.adminGet<AdsAnalytics>(
        `${API_ENDPOINTS.ADMIN.ANALYTICS.ADS}?timeframe=${timeframe}`
      );
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch ads analytics');
      }
      
      return response.data!;
    },
  });
}

export function useUsersAnalytics(timeframe: 'week' | 'month' | 'year' = 'month') {
  return useQuery({
    queryKey: ['users-analytics', timeframe],
    queryFn: async () => {
      const response = await apiClient.adminGet<UsersAnalytics>(
        `${API_ENDPOINTS.ADMIN.ANALYTICS.USERS}?timeframe=${timeframe}`
      );
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch users analytics');
      }
      
      return response.data!;
    },
  });
}

export interface CategoryAnalytics {
  totalCategories: number;
  categoryPerformance: {
    categoryId: string;
    categoryName: string;
    adCount: number;
    averagePrice: number;
    popularityTrend: number; // percentage change
  }[];
  categoryDistribution: {
    categoryName: string;
    percentage: number;
    adCount: number;
  }[];
}

export function useCategoriesAnalytics() {
  return useQuery({
    queryKey: ['categories-analytics'],
    queryFn: async () => {
      const response = await apiClient.adminGet<CategoryAnalytics>(
        API_ENDPOINTS.ADMIN.ANALYTICS.CATEGORIES
      );
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch categories analytics');
      }
      
      return response.data!;
    },
  });
}

export interface RevenueAnalytics {
  totalRevenue: number;
  revenueThisMonth: number;
  revenueGrowth: number; // percentage
  revenueByMonth: {
    month: string;
    revenue: number;
  }[];
  revenueByCategory: {
    categoryName: string;
    revenue: number;
    percentage: number;
  }[];
  averageTransactionValue: number;
}

export function useRevenueAnalytics() {
  return useQuery({
    queryKey: ['revenue-analytics'],
    queryFn: async () => {
      const response = await apiClient.adminGet<RevenueAnalytics>(
        API_ENDPOINTS.ADMIN.ANALYTICS.REVENUE
      );
      
      if (!response.success) {
        throw new Error(response.error || 'Failed to fetch revenue analytics');
      }
      
      return response.data!;
    },
  });
}