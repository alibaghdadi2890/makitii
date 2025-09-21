/**
 * Token management utility with automatic refresh functionality
 */

import { authStorage } from './secure-storage';
import { API_CONFIG, API_ENDPOINTS } from '@/config';

export interface TokenData {
  accessToken: string;
  refreshToken?: string;
  expiresIn?: number;
  tokenType?: string;
}

export interface RefreshTokenResponse {
  accessToken: string;
  refreshToken?: string;
  expiresIn: number;
}

class TokenManager {
  private refreshPromise: Promise<string | null> | null = null;
  private expirationTimer: NodeJS.Timeout | null = null;
  private lastRefreshTime: number = 0;
  private readonly REFRESH_COOLDOWN = 30000; // 30 seconds cooldown between refresh attempts

  /**
   * Set tokens and schedule automatic refresh
   */
  setTokens(tokenData: TokenData): void {
    const { accessToken, refreshToken, expiresIn } = tokenData;
    
    authStorage.setTokens(accessToken, refreshToken);
    
    if (expiresIn) {
      this.scheduleTokenRefresh(expiresIn);
    }
  }

  /**
   * Get current access token, refresh if expired
   */
  async getValidToken(): Promise<string | null> {
    const accessToken = authStorage.getAccessToken();
    
    if (!accessToken) {
      return null;
    }

    // If token is about to expire (within 5 minutes), refresh it
    // But respect the cooldown period to prevent infinite loops
    if (this.isTokenExpiringSoon(accessToken) && this.canRefresh()) {
      return await this.refreshToken();
    }

    return accessToken;
  }

  /**
   * Refresh the access token using refresh token
   */
  async refreshToken(): Promise<string | null> {
    // If refresh is already in progress, return the same promise
    if (this.refreshPromise) {
      return this.refreshPromise;
    }

    // Check cooldown period
    if (!this.canRefresh()) {
      console.log('🔄 TokenManager: Refresh in cooldown period, returning existing token');
      return authStorage.getAccessToken();
    }

    this.refreshPromise = this.performTokenRefresh();
    
    try {
      const newToken = await this.refreshPromise;
      return newToken;
    } finally {
      this.refreshPromise = null;
    }
  }

  /**
   * Clear all tokens and cancel refresh timer
   */
  clearTokens(): void {
    authStorage.clearTokens();
    
    if (this.expirationTimer) {
      clearTimeout(this.expirationTimer);
      this.expirationTimer = null;
    }
    
    this.refreshPromise = null;
    this.lastRefreshTime = 0;
  }

  /**
   * Check if user is authenticated
   */
  isAuthenticated(): boolean {
    const token = authStorage.getAccessToken();
    const hasToken = !!token;
    const isExpired = token ? this.isTokenExpired(token) : true;
    const result = hasToken && !isExpired;
    
    return result;
  }

  private async performTokenRefresh(): Promise<string | null> {
    const refreshToken = authStorage.getRefreshToken();
    
    if (!refreshToken) {
      this.clearTokens();
      return null;
    }

    // Update last refresh time to prevent concurrent attempts
    this.lastRefreshTime = Date.now();
    
    console.log('🔄 TokenManager: Starting token refresh...');

    try {
      const response = await fetch(`${API_CONFIG.BASE_URL}${API_ENDPOINTS.AUTH.REFRESH}`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ refreshToken }),
      });

      if (!response.ok) {
        throw new Error(`Token refresh failed: ${response.status}`);
      }

      const data: RefreshTokenResponse = await response.json();
      
      console.log('🔄 TokenManager: Token refresh successful');
      
      // Update tokens WITHOUT calling setTokens to avoid recursive scheduling
      authStorage.setTokens(data.accessToken, data.refreshToken || refreshToken);
      
      // Schedule next refresh manually without recursion
      this.scheduleTokenRefresh(data.expiresIn);

      return data.accessToken;
    } catch (error) {
      console.error('Token refresh failed:', error);
      this.clearTokens();
      
      // Redirect to login if we're in the browser
      if (typeof window !== 'undefined') {
        window.location.href = '/auth/login';
      }
      
      return null;
    }
  }

  private scheduleTokenRefresh(expiresIn: number): void {
    // Clear existing timer
    if (this.expirationTimer) {
      clearTimeout(this.expirationTimer);
    }
    // Schedule refresh 5 minutes before expiration, but not less than 30 seconds
    const refreshTime = Math.max((expiresIn - 300) * 1000, 30000);
    
    console.log(`🔄 TokenManager: Scheduling token refresh in ${Math.floor(refreshTime / 1000)} seconds`);
    
    this.expirationTimer = setTimeout(() => {
      console.log('🔄 TokenManager: Scheduled refresh triggered');
      this.refreshToken().catch((error) => {
        console.error('Scheduled token refresh failed:', error);
      });
    }, refreshTime);
  }

  private isTokenExpired(token: string): boolean {
    try {
      const payload = this.parseJWTPayload(token);
      const currentTime = Math.floor(Date.now() / 1000);
      return payload.exp ? payload.exp < currentTime : false;
    } catch {
      return true;
    }
  }

  private isTokenExpiringSoon(token: string): boolean {
    try {
      const payload = this.parseJWTPayload(token);
      const currentTime = Math.floor(Date.now() / 1000);
      const fiveMinutesFromNow = currentTime + 300; // 5 minutes
      return payload.exp ? payload.exp < fiveMinutesFromNow : true;
    } catch {
      return true;
    }
  }

  private canRefresh(): boolean {
    const now = Date.now();
    const timeSinceLastRefresh = now - this.lastRefreshTime;
    return timeSinceLastRefresh >= this.REFRESH_COOLDOWN;
  }

  private parseJWTPayload(token: string): any {
    const parts = token.split('.');
    if (parts.length !== 3) {
      throw new Error('Invalid JWT token');
    }

    const payload = parts[1];
    const decoded = atob(payload.replace(/-/g, '+').replace(/_/g, '/'));
    return JSON.parse(decoded);
  }

  /**
   * Extract user role from token payload
   */
  getUserRole(): string | null {
    const token = authStorage.getAccessToken();
    if (!token) {
      return null;
    }

    try {
      const payload = this.parseJWTPayload(token);
      
      // Try multiple possible role claim formats
      const possibleRoles = [
        payload.role,
        payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'],
        payload.roles?.[0], // If roles is an array, take first
        payload.user_roles?.[0],
        payload.realm_access?.roles?.[0], // Keycloak format
        payload.resource_access?.['makitii-admin']?.roles?.[0], // Keycloak client-specific
        payload.authorities?.[0], // Spring Security format
        payload.groups?.[0] // Groups format
      ];
      
      const role = possibleRoles.find(r => r && typeof r === 'string');
      return role || null;
    } catch (error) {
      console.error('🔑 TokenManager: Error parsing token for role:', error);
      return null;
    }
  }

  /**
   * Extract user ID from token payload
   */
  getUserId(): string | null {
    const token = authStorage.getAccessToken();
    if (!token) return null;

    try {
      const payload = this.parseJWTPayload(token);
      return payload.sub || payload.userId || payload.id || null;
    } catch {
      return null;
    }
  }
}

export const tokenManager = new TokenManager();