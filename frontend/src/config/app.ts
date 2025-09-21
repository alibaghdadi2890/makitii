export const APP_CONFIG = {
  NAME: process.env.NEXT_PUBLIC_APP_NAME || 'Makitii',
  VERSION: process.env.NEXT_PUBLIC_APP_VERSION || '1.0.0',
  DESCRIPTION: 'Modern classified ads platform',
} as const;

export const IMAGE_CONFIG = {
  MAX_FILE_SIZE: parseInt(process.env.NEXT_PUBLIC_MAX_FILE_SIZE || '5242880'),
  ALLOWED_TYPES: (process.env.NEXT_PUBLIC_ALLOWED_IMAGE_TYPES || 'image/jpeg,image/jpg,image/png,image/webp').split(','),
  THUMBNAIL_SIZE: 300,
} as const;

export const STORAGE_KEYS = {
  AUTH_TOKEN: 'makitii_auth_token',
  REFRESH_TOKEN: 'makitii_refresh_token',
  USER_PROFILE: 'makitii_user_profile',
  THEME: 'makitii_theme',
} as const;

export const ROUTES = {
  HOME: '/',
  LOGIN: '/auth/login',
  REGISTER: '/auth/register',
  PROFILE: '/dashboard/profile',
  DASHBOARD: '/dashboard',
  ADS: '/ads',
  CREATE_AD: '/dashboard/ads/new',
  EDIT_AD: (id: string) => `/dashboard/ads/${id}/edit`,
  AD_DETAILS: (slug: string) => `/ads/${slug}`,
  CATEGORIES: '/categories',
  CATEGORY: (slug: string) => `/categories/${slug}`,
  USER_ADS: '/dashboard/ads',
  
  // Organization routes
  ORGANIZATION: (id: string) => `/organizations/${id}`,
  BECOME_ORGANIZATION: '/dashboard/become-organization',
  ORGANIZATION_MANAGEMENT: '/dashboard/organization',
  
  // Admin organization routes
  ADMIN_ORGANIZATIONS: '/admin/organizations',
  ADMIN_ORGANIZATION: (id: string) => `/admin/organizations/${id}`,
  ADMIN_ORGANIZATION_NEW: '/admin/organizations/new',
  ADMIN_ORGANIZATION_REQUESTS: '/admin/organization-requests',
} as const;