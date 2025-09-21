/**
 * Secure storage utility for handling sensitive data like tokens
 * Uses httpOnly cookies for better security when possible
 */

import { STORAGE_KEYS } from '@/config/app';

export interface SecureStorage {
  getItem(key: string): string | null;
  setItem(key: string, value: string, options?: StorageOptions): void;
  removeItem(key: string): void;
  clear(): void;
}

export interface StorageOptions {
  httpOnly?: boolean;
  secure?: boolean;
  sameSite?: 'strict' | 'lax' | 'none';
  maxAge?: number; // in seconds
  path?: string;
}

class SecureStorageImpl implements SecureStorage {
  private isServer(): boolean {
    return typeof window === 'undefined';
  }

  getItem(key: string): string | null {
    if (this.isServer()) return null;

    // Try to get from httpOnly cookie first (more secure)
    const cookieValue = this.getCookieValue(key);
    if (cookieValue) return cookieValue;

    // Fallback to localStorage for development
    try {
      return localStorage.getItem(key);
    } catch {
      return null;
    }
  }

  setItem(key: string, value: string, options: StorageOptions = {}): void {
    if (this.isServer()) return;

    const {
      httpOnly = false,
      secure = window.location.protocol === 'https:',
      sameSite = 'strict',
      maxAge = 24 * 60 * 60, // 24 hours default
      path = '/'
    } = options;

    // For sensitive data, prefer cookies
    if (key.includes('token') || key.includes('auth')) {
      this.setCookie(key, value, {
        httpOnly,
        secure,
        sameSite,
        maxAge,
        path
      });
      return;
    }

    // For non-sensitive data, use localStorage
    try {
      localStorage.setItem(key, value);
    } catch (error) {
      console.warn('Failed to set localStorage item:', error);
    }
  }

  removeItem(key: string): void {
    if (this.isServer()) return;

    // Remove from both cookie and localStorage
    this.removeCookie(key);
    
    try {
      localStorage.removeItem(key);
    } catch (error) {
      console.warn('Failed to remove localStorage item:', error);
    }
  }

  clear(): void {
    if (this.isServer()) return;

    // Clear auth-related cookies
    Object.values(STORAGE_KEYS).forEach(key => {
      this.removeCookie(key);
    });

    // Clear localStorage auth data
    try {
      Object.values(STORAGE_KEYS).forEach(key => {
        localStorage.removeItem(key);
      });
    } catch (error) {
      console.warn('Failed to clear localStorage:', error);
    }
  }

  private getCookieValue(name: string): string | null {
    if (this.isServer()) return null;

    const cookies = document.cookie.split(';');
    for (let cookie of cookies) {
      const [key, value] = cookie.trim().split('=');
      if (key === name) {
        return decodeURIComponent(value);
      }
    }
    return null;
  }

  private setCookie(name: string, value: string, options: StorageOptions): void {
    if (this.isServer()) return;

    let cookieString = `${name}=${encodeURIComponent(value)}`;

    if (options.maxAge) {
      cookieString += `; Max-Age=${options.maxAge}`;
    }

    if (options.path) {
      cookieString += `; Path=${options.path}`;
    }

    if (options.secure) {
      cookieString += '; Secure';
    }

    if (options.sameSite) {
      cookieString += `; SameSite=${options.sameSite}`;
    }

    if (options.httpOnly) {
      // Note: httpOnly can only be set server-side
      // This is a reminder for server-side cookie setting
      console.warn('httpOnly cookies must be set server-side');
    }

    document.cookie = cookieString;
  }

  private removeCookie(name: string): void {
    if (this.isServer()) return;

    document.cookie = `${name}=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;`;
  }
}

export const secureStorage = new SecureStorageImpl();

// Utility functions for specific use cases
export const authStorage = {
  setTokens: (accessToken: string, refreshToken?: string) => {
    secureStorage.setItem(STORAGE_KEYS.AUTH_TOKEN, accessToken, {
      secure: true,
      sameSite: 'strict',
      maxAge: 15 * 60, // 15 minutes for access token
    });

    if (refreshToken) {
      secureStorage.setItem(STORAGE_KEYS.REFRESH_TOKEN, refreshToken, {
        secure: true,
        sameSite: 'strict',
        maxAge: 7 * 24 * 60 * 60, // 7 days for refresh token
      });
    }
  },

  getAccessToken: () => secureStorage.getItem(STORAGE_KEYS.AUTH_TOKEN),
  getRefreshToken: () => secureStorage.getItem(STORAGE_KEYS.REFRESH_TOKEN),
  getItem: (key: string) => secureStorage.getItem(key),
  removeItem: (key: string) => secureStorage.removeItem(key),
  clear: () => secureStorage.clear(),

  clearTokens: () => {
    secureStorage.removeItem(STORAGE_KEYS.AUTH_TOKEN);
    secureStorage.removeItem(STORAGE_KEYS.REFRESH_TOKEN);
  },

  setUserProfile: (profile: object) => {
    secureStorage.setItem(STORAGE_KEYS.USER_PROFILE, JSON.stringify(profile));
  },

  getUserProfile: () => {
    const profile = secureStorage.getItem(STORAGE_KEYS.USER_PROFILE);
    return profile ? JSON.parse(profile) : null;
  },
};