export * from './api';
export * from './ad-card';

// Common UI Types
export interface SelectOption {
  value: string;
  label: string;
  disabled?: boolean;
}

export interface PaginationParams {
  page: number;
  limit: number;
  sortBy?: string;
  sortOrder?: 'asc' | 'desc';
}

export interface SearchFilters {
  query?: string;
  categoryId?: string;
  minPrice?: number;
  maxPrice?: number;
  city?: string;
  country?: string;
  sortBy?: 'newest' | 'oldest' | 'price_low_high' | 'price_high_low' | 'title_a_z' | 'title_z_a';
  dateRange?: 'today' | 'week' | 'month' | 'year' | 'custom';
  customDateFrom?: string;
  customDateTo?: string;
  hasImages?: boolean;
  hasPrice?: boolean;
  properties?: { [propertyId: string]: string };
  // Organization filtering
  organizationId?: string;
  isOrganizationAd?: boolean;
  [key: string]: unknown;
}

// Review and Rating Types
export interface Review {
  id: string;
  reviewerId: string;
  reviewerName: string;
  revieweeId: string;
  revieweeName: string;
  adId?: string;
  adTitle?: string;
  rating: number; // 1-5 stars
  comment: string;
  createdAt: string;
  isPublic: boolean;
}

export interface UserRating {
  userId: string;
  averageRating: number;
  totalReviews: number;
  ratingBreakdown: {
    1: number;
    2: number;
    3: number;
    4: number;
    5: number;
  };
}

// Messaging Types
export interface Message {
  id: string;
  conversationId: string;
  senderId: string;
  senderName: string;
  receiverId: string;
  receiverName: string;
  content: string;
  messageType: 'text' | 'image' | 'system';
  isRead: boolean;
  createdAt: string;
  modifiedAt: string;
}

export interface Conversation {
  id: string;
  participants: {
    id: string;
    name: string;
    avatar?: string;
  }[];
  adId?: string;
  adTitle?: string;
  adSlug?: string;
  lastMessage?: Message;
  unreadCount: number;
  createdAt: string;
  modifiedAt: string;
}

// Analytics Types
export interface AnalyticsOverview {
  totalAds: number;
  totalUsers: number;
  totalCategories: number;
  totalRevenue: number;
  adsThisMonth: number;
  usersThisMonth: number;
  revenueThisMonth: number;
  averageAdsPerUser: number;
  topCategories: {
    categoryName: string;
    adCount: number;
    percentage: number;
  }[];
  recentActivity: {
    type: 'user_registered' | 'ad_created' | 'ad_approved' | 'ad_rejected';
    message: string;
    timestamp: string;
  }[];
}

export interface AdsAnalytics {
  totalAds: number;
  adsByStatus: {
    approved: number;
    pending: number;
    rejected: number;
    archived: number;
  };
  adsByTimeframe: {
    date: string;
    count: number;
  }[];
  topCategories: {
    categoryName: string;
    adCount: number;
  }[];
  averageApprovalTime: number; // in hours
  conversionRate: number; // percentage of draft to published
}

export interface UsersAnalytics {
  totalUsers: number;
  activeUsers: number;
  newUsersThisMonth: number;
  userGrowth: {
    date: string;
    count: number;
  }[];
  usersByLocation: {
    city: string;
    userCount: number;
  }[];
  averageAdsPerUser: number;
  topUsers: {
    userId: string;
    userName: string;
    adCount: number;
    rating: number;
  }[];
}

// Form Types
export interface FormError {
  field: string;
  message: string;
}

export interface LoadingState {
  isLoading: boolean;
  error?: string;
}

// Theme Types
export type Theme = 'light' | 'dark' | 'system';

// Navigation Types
export interface NavItem {
  label: string;
  href: string;
  icon?: string;
  children?: NavItem[];
}