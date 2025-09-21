// Simplified types for Ad Card display - matches backend AdDto structure
export interface AdCardData {
  id: string;
  title: string;
  slug: string;
  price?: number;
  currency?: string;
  categoryName: string;
  city?: string;
  country?: string;
  userName: string;
  isFeatured: boolean;
  createdAt: string;
  status: string;
  images: AdCardImage[];
  organization?: AdCardOrganization;
}

export interface AdCardOrganization {
  id: string;
  name: string;
  logoUrl?: string;
  isVerified?: boolean;
  city?: string;
  country?: string;
  website?: string;
}

export interface AdCardImage {
  id: string;
  imageUrl: string;
  thumbnailUrl?: string;
  isPrimary: boolean;
  displayOrder: number;
}

// Transformation functions to convert backend AdDto to AdCardData
export function transformToAdCardData(backendAd: unknown): AdCardData {
  const ad = backendAd as Record<string, unknown>;
  const images = Array.isArray(ad.images) ? ad.images : [];
  const organization = ad.organization as Record<string, unknown> | undefined;
  
  return {
    id: String(ad.id || ''),
    title: String(ad.title || ''),
    slug: String(ad.slug || ''),
    price: typeof ad.price === 'number' ? ad.price : undefined,
    currency: String(ad.currency || 'USD'),
    categoryName: String(ad.categoryName || ''),
    city: ad.city ? String(ad.city) : undefined,
    country: ad.country ? String(ad.country) : undefined,
    userName: String(ad.userName || ''),
    isFeatured: Boolean(ad.isFeatured),
    createdAt: String(ad.createdAt || ''),
    status: String(ad.status || ''),
    images: images.map((img: unknown) => {
      const image = img as Record<string, unknown>;
      return {
        id: String(image.id || ''),
        imageUrl: String(image.imageUrl || ''),
        thumbnailUrl: image.thumbnailUrl ? String(image.thumbnailUrl) : undefined,
        isPrimary: Boolean(image.isPrimary),
        displayOrder: Number(image.displayOrder || 0),
      };
    }),
    organization: organization ? {
      id: String(organization.id || ''),
      name: String(organization.name || ''),
      logoUrl: organization.logoUrl ? String(organization.logoUrl) : undefined,
      isVerified: Boolean(organization.isVerified),
      city: organization.city ? String(organization.city) : undefined,
      country: organization.country ? String(organization.country) : undefined,
      website: organization.website ? String(organization.website) : undefined,
    } : undefined,
  };
}