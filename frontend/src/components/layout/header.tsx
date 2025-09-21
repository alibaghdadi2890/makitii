'use client';

import Link from 'next/link';
import { useQueryClient } from '@tanstack/react-query';
import { useAuthStore } from '@/stores/auth-store';
import { Button } from '@/components/ui/button';
import { APP_CONFIG, ROUTES } from '@/config';

export function Header() {
  const { user, isAuthenticated, logout } = useAuthStore();
  const queryClient = useQueryClient();

  const handleLogout = () => {
    logout(queryClient);
  };

  return (
    <header className="border-b border-gray-200 bg-white">
      <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div className="flex h-16 items-center justify-between">
          {/* Logo */}
          <div className="flex items-center">
            <Link href={ROUTES.HOME} className="text-2xl font-bold text-gray-900">
              {APP_CONFIG.NAME}
            </Link>
          </div>

          {/* Navigation */}
          <nav className="hidden md:flex items-center space-x-8">
            <Link href={ROUTES.HOME} className="text-gray-700 hover:text-gray-900">
              Home
            </Link>
            <Link href={ROUTES.ADS} className="text-gray-700 hover:text-gray-900">
              Browse Ads
            </Link>
            <Link href={ROUTES.CATEGORIES} className="text-gray-700 hover:text-gray-900">
              Categories
            </Link>
          </nav>

          {/* Auth Section */}
          <div className="flex items-center space-x-4">
            {isAuthenticated && user ? (
              <>
                <Link href={ROUTES.CREATE_AD}>
                  <Button variant="primary" size="sm">
                    Post Ad
                  </Button>
                </Link>
                <div className="flex items-center space-x-2">
                  <span className="text-sm text-gray-700">
                    Hello, {user.firstName}
                  </span>
                  <Link href={ROUTES.DASHBOARD}>
                    <Button variant="ghost" size="sm">
                      Dashboard
                    </Button>
                  </Link>
                  <Button variant="ghost" size="sm" onClick={handleLogout}>
                    Logout
                  </Button>
                </div>
              </>
            ) : (
              <div className="flex items-center space-x-2">
                <Link href={ROUTES.LOGIN}>
                  <Button variant="ghost" size="sm">
                    Login
                  </Button>
                </Link>
                <Link href={ROUTES.REGISTER}>
                  <Button variant="primary" size="sm">
                    Sign Up
                  </Button>
                </Link>
              </div>
            )}
          </div>
        </div>
      </div>
    </header>
  );
}