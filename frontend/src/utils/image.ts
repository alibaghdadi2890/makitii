import { API_CONFIG } from '@/config';

/**
 * Constructs a full image URL from a potentially relative path
 */
export function getImageUrl(imagePath: string | undefined): string | null {
  if (!imagePath) return null;
  
  // If already a full URL, return as is
  if (imagePath.startsWith('http://') || imagePath.startsWith('https://')) {
    return imagePath;
  }
  
  // If relative path, construct full URL
  if (imagePath.startsWith('/')) {
    return `${API_CONFIG.BASE_URL}${imagePath}`;
  }
  
  // If path doesn't start with /, assume it's relative to uploads
  return `${API_CONFIG.BASE_URL}/uploads/${imagePath}`;
}

/**
 * Gets the thumbnail URL with fallback to main image URL
 */
export function getThumbnailUrl(imageUrl: string | undefined, thumbnailUrl: string | undefined): string | null {
  return getImageUrl(thumbnailUrl) || getImageUrl(imageUrl);
}