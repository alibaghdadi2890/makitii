export const API_CONFIG = {
  BASE_URL: process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5018',
  //ADMIN_BASE_URL: process.env.NEXT_PUBLIC_ADMIN_API_URL || 'http://localhost:5267',
  TIMEOUT: 10000,
  RETRY_ATTEMPTS: 3,
} as const;

export const API_ENDPOINTS = {
  // Authentication
  AUTH: {
    REGISTER: '/api/auth/register',
    LOGIN: '/api/auth/login',
    REFRESH: '/api/auth/refresh',
    LOGOUT: '/api/auth/logout',
  },
  
  // Users
  USERS: {
    PROFILE: '/api/user/profile',
    UPDATE: '/api/user/profile',
  },
  
  // Categories
  CATEGORIES: {
    LIST: '/api/categories',
    DETAILS: (id: string) => `/api/categories/${id}`,
  },
  
  // Ads
  ADS: {
    LIST: '/api/ads',
    CREATE: '/api/ads/user',
    USER_ADS: '/api/ads/user',
    DETAILS: (id: string) => `/api/ads/${id}`,
    BY_SLUG: (slug: string) => `/api/ads/slug/${slug}`,
    UPDATE: (id: string) => `/api/ads/user/${id}`,
    DELETE: (id: string) => `/api/ads/user/${id}`,
    PUBLISH: (id: string) => `/api/ads/user/${id}/publish`,
    TRACK_VIEW: (id: string) => `/api/ads/${id}/views`,
  },
  
  // Images
  IMAGES: {
    UPLOAD: '/api/images/upload',
    DELETE_TEMP: (tempId: string) => `/api/images/temp/${tempId}`,
    DELETE_PERMANENT: (fileName: string) => `/api/images/permanent/${fileName}`,
  },
  
  // Reviews
  REVIEWS: {
    LIST: '/api/reviews',
    CREATE: '/api/reviews',
    USER_REVIEWS: (userId: string) => `/api/reviews/user/${userId}`,
    MY_REVIEWS: '/api/reviews/my-reviews',
    UPDATE: (id: string) => `/api/reviews/${id}`,
    DELETE: (id: string) => `/api/reviews/${id}`,
  },
  
  // Messages
  MESSAGES: {
    CONVERSATIONS: '/api/messages/conversations',
    CONVERSATION: (id: string) => `/api/messages/conversations/${id}`,
    SEND: '/api/messages/send',
    MARK_READ: (conversationId: string) => `/api/messages/conversations/${conversationId}/read`,
    START_CONVERSATION: '/api/messages/conversations/start',
  },
  
  // Health
  HEALTH: '/api/health',

  // Admin endpoints
  ADMIN: {
    CATEGORIES: {
      LIST: '/admin/categories',
      CREATE: '/admin/categories',
      DETAILS: (id: string) => `/admin/categories/${id}`,
      UPDATE: (id: string) => `/admin/categories/${id}`,
      DELETE: (id: string) => `/admin/categories/${id}`,
    },
    ADS: {
      LIST: '/admin/ads',
      DETAILS: (id: string) => `/admin/ads/${id}`,
      UPDATE_STATUS: (id: string) => `/admin/ads/${id}/status`,
      DELETE: (id: string) => `/admin/ads/${id}`,
      CREATE_ORGANIZATION_AD: (organizationId: string) => `/admin/ads/organizations/${organizationId}`,
    },
    USERS: {
      LIST: '/admin/users',
      DETAILS: (id: string) => `/admin/users/${id}`,
      UPDATE: (id: string) => `/admin/users/${id}`,
      DELETE: (id: string) => `/admin/users/${id}`,
    },
    ANALYTICS: {
      OVERVIEW: '/admin/analytics/overview',
      ADS: '/admin/analytics/ads',
      USERS: '/admin/analytics/users',
      CATEGORIES: '/admin/analytics/categories',
      REVENUE: '/admin/analytics/revenue',
    },
    ORGANIZATIONS: {
      LIST: '/admin/organizations',
      CREATE: '/admin/organizations',
      DETAILS: (id: string) => `/admin/organizations/${id}`,
      UPDATE: (id: string) => `/admin/organizations/${id}`,
      DELETE: (id: string) => `/admin/organizations/${id}`,
    },
  },
} as const;