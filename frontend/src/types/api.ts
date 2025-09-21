// Base API Response Types
export interface ApiResponse<T = unknown> {
  data?: T;
  message?: string;
  error?: string;
  success: boolean;
}

// View Tracking Types
export interface TrackAdViewRequest {
  sessionToken?: string;
  dwellTimeSeconds?: number;
  referrerUrl?: string;
  pageUrl?: string;
  userAgent?: string;
  ipAddress?: string;
  country?: string;
  city?: string;
  region?: string;
}

export interface TrackAdViewResponse {
  success: boolean;
  message?: string;
}

export interface PaginatedResponse<T = unknown> {
  data: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}

// Authentication Types
export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  confirmPassword: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string;
  city?: string;
  country?: string;
}

export interface LogoutRequest {
  refreshToken: string;
}

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
  user: UserProfile;
}

export interface TokenResponse {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
  tokenType: string;
}

// User Types
export interface UserProfile {
  id: string;
  keycloakId: string;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  phoneNumber?: string;
  isEmailConfirmed: boolean;
  isPhoneConfirmed: boolean;
  lastLoginAt?: string;
  profileImageUrl?: string;
  bio?: string;
  city?: string;
  country?: string;
  role?: string;
  roles?: string[];
  createdAt: string;
  updatedAt: string;
}

// Category Types
export interface Category {
  id: string;
  name: string;
  slug: string;
  description?: string;
  iconUrl?: string;
  imageUrl?: string;
  parentCategoryId?: string;
  isActive: boolean;
  displayOrder: number;
  sortOrder?: number;
  isFeatured?: boolean;
  properties: CategoryProperty[];
  createdAt: string;
  updatedAt: string;
  modifiedAt: string;
}

export interface CategoryProperty {
  id: string;
  categoryId: string;
  name: string;
  displayName: string;
  description?: string;
  propertyType: PropertyType;
  propertyTypeName: string;
  isRequired: boolean;
  isSearchable: boolean;
  isFilterable: boolean;
  displayOrder: number;
  defaultValue?: string;
  validationRules?: string;
  options: string[];
  minLength?: number;
  maxLength?: number;
  minValue?: number;
  maxValue?: number;
  placeholder?: string;
  helpText?: string;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
  changeStatus?: ChangeStatus;
}

export type PropertyType = 
  | 'Text' 
  | 'Number' 
  | 'Boolean' 
  | 'Date' 
  | 'Dropdown' 
  | 'MultiSelect' 
  | 'Currency' 
  | 'Email' 
  | 'Phone' 
  | 'Url' 
  | 'Range' 
  | 'Checkbox' 
  | 'Radio' 
  | 'File';

export type ChangeStatus = 'Added' | 'Modified' | 'Deleted' | 'Unchanged';

export interface PropertyConfiguration {
  textConfig?: {
    maxLength?: number;
    minLength?: number;
    placeholder?: string;
  };
  numberConfig?: {
    min?: number;
    max?: number;
    step?: number;
    unit?: string;
  };
  dropdownConfig?: {
    options: DropdownOption[];
    allowMultiple?: boolean;
  };
  rangeConfig?: {
    min: number;
    max: number;
    step?: number;
    unit?: string;
  };
}

export interface DropdownOption {
  value: string;
  label: string;
  sortOrder: number;
}

// Organization Types
export interface Organization {
  id: string;
  name: string;
  description: string;
  contactPhone: string;
  logoUrl?: string;
  status: OrganizationStatus;
  website?: string;
  address?: string;
  city?: string;
  country?: string;
  contactEmail?: string;
  approvedAt?: string;
  approvedBy?: string;
  suspendedAt?: string;
  suspendedBy?: string;
  suspensionReason?: string;
  members: OrganizationMember[];
  createdAt: string;
  updatedAt?: string;
  isActive: boolean;
  isPending: boolean;
  isSuspended: boolean;
}

export type OrganizationStatus = 'Draft' | 'PendingApproval' | 'Active' | 'Suspended' | 'Rejected';

export interface OrganizationMember {
  id: string;
  organizationId: string;
  userId: string;
  role: OrganizationMemberRole;
  joinedAt: string;
  addedBy?: string;
  isActive: boolean;
  user?: {
    id: string;
    fullName: string;
    email?: string;
    city?: string;
    country?: string;
    profileImageUrl?: string;
  };
}

export type OrganizationMemberRole = 'Owner' | 'Admin' | 'Member';

export interface OrganizationRequest {
  id: string;
  userId: string;
  organizationName: string;
  description: string;
  contactPhone: string;
  comments?: string;
  status: OrganizationRequestStatus;
  statusName: string;
  submittedAt?: string;
  processedAt?: string;
  processedBy?: string;
  rejectionReason?: string;
  createdAt: string;
  updatedAt?: string;
  isPending: boolean;
  isApproved: boolean;
  isRejected: boolean;
  user?: {
    id: string;
    keycloakId: string;
    email: string;
    firstName: string;
    lastName: string;
    fullName: string;
    phoneNumber?: string;
    isEmailConfirmed: boolean;
    isPhoneConfirmed: boolean;
    lastLoginAt?: string;
  };
}

export type OrganizationRequestStatus = 'Pending' | 'Approved' | 'Rejected';

// Organization Request DTOs
export interface CreateOrganizationRequestRequest {
  organizationName: string;
  description: string;
  contactPhone: string;
  comments?: string;
}

export interface ApproveOrganizationRequestRequest {
  approvalNotes?: string;
}

export interface RejectOrganizationRequestRequest {
  rejectionReason: string;
}

// Organization Management DTOs
export interface CreateOrganizationRequest {
  name: string;
  description: string;
  contactPhone: string;
  logoUrl?: string;
  website?: string;
  address?: string;
  city?: string;
  country?: string;
  contactEmail?: string;
}

export interface UpdateOrganizationRequest {
  name?: string;
  description?: string;
  contactPhone?: string;
  logoUrl?: string;
  logoTempId?: string;
  website?: string;
  address?: string;
  city?: string;
  country?: string;
  contactEmail?: string;
}

export interface AddMemberRequest {
  userId: string;
  role: OrganizationMemberRole;
}

// Organization Statistics
export interface OrganizationStatistics {
  totalOrganizations: number;
  activeOrganizations: number;
  pendingOrganizations: number;
  suspendedOrganizations: number;
  totalMembers: number;
  organizationsThisMonth: number;
  averageMembersPerOrganization: number;
}

export interface OrganizationRequestStatistics {
  totalRequests: number;
  pendingRequests: number;
  approvedRequests: number;
  rejectedRequests: number;
  requestsThisMonth: number;
  approvalRate: number;
  averageProcessingDays: number;
}

// Ad Types (Updated with Organization support)
export interface Ad {
  id: string;
  title: string;
  slug: string;
  description: string;
  price?: number;
  currency?: string;
  isPriceNegotiable: boolean;
  contactPhone?: string;
  contactEmail?: string;
  location?: string;
  city?: string;
  country?: string;
  latitude?: number;
  longitude?: number;
  status: AdStatus;
  publishedAt?: string;
  expiresAt?: string;
  viewsCount: number;
  isFeatured: boolean;
  featuredUntil?: string;
  isUrgent: boolean;
  urgentUntil?: string;
  tags: string[];
  categoryId: string;
  categoryName: string;
  userId: string;
  userName: string;
  user: {
    id: string;
    fullName: string;
    email?: string;
    city?: string;
    country?: string;
    profileImageUrl?: string;
  };
  // Organization information (if ad is posted by organization)
  organizationId?: string;
  organization?: {
    id: string;
    name: string;
    logoUrl?: string;
    website?: string;
    contactPhone?: string;
    city?: string;
    country?: string;
    isVerified: boolean;
  };
  images: AdImage[];
  properties: AdPropertyValue[];
  createdAt: string;
  updatedAt: string;
  isActive: boolean;
  isExpired: boolean;
  isPending: boolean;
  isOrganizationAd: boolean;
}

export type AdStatus = 'Draft' | 'PendingApproval' | 'Approved' | 'Rejected' | 'Expired' | 'Sold';

export interface AdImage {
  id: string;
  fileName: string;
  imageUrl: string;
  thumbnailUrl?: string;
  isPrimary: boolean;
  displayOrder: number;
  altText?: string;
  // For compatibility with existing code
  originalFileName?: string;
  filePath?: string;
  thumbnailPath?: string;
  fileSize?: number;
  contentType?: string;
  sortOrder?: number;
  createdAt?: string;
}

export interface AdPropertyValue {
  id: string;
  categoryPropertyId: string;
  value: string;
  propertyName: string;
  displayName: string;
  propertyType: PropertyType;
}

export interface CreateAdRequest {
  title: string;
  description: string;
  price?: number;
  currency?: string;
  isPriceNegotiable?: boolean;
  contactPhone?: string;
  contactEmail?: string;
  location?: string;
  city?: string;
  country?: string;
  latitude?: number;
  longitude?: number;
  tags?: string;
  categoryId: string;
  properties: CreateAdPropertyValue[];
  images: AdImageMetadataRequest[];
  expiresAt?: string;
  // Optional organization context (for admin creating ads on behalf of organization)
  organizationId?: string;
}

export interface CreateAdPropertyValue {
  categoryPropertyId: string;
  value: string;
}

export interface AdImageMetadataRequest {
  tempId: string;
  isPrimary: boolean;
  displayOrder: number;
  altText?: string;
}

// Image Types
export interface ImageMetadata {
  tempId: string;
  originalFileName: string;
  tempFileName: string;
  contentType: string;
  fileSize: number;
  width?: number;
  height?: number;
  tempImageUrl: string;
  tempThumbnailUrl: string;
  expiresAt: string;
}

export interface ImageUploadResponse {
  tempId: string;
  originalFileName: string;
  tempFileName: string;
  contentType: string;
  fileSize: number;
  width?: number;
  height?: number;
  tempImageUrl: string;
  tempThumbnailUrl: string;
  expiresAt: string;
}