'use client';

import { useEffect } from 'react';
import { useRouter, usePathname } from 'next/navigation';
import Link from 'next/link';
import { 
  Home, 
  Plus, 
  FileText, 
  User, 
  Building2, 
  Users,
  MessageSquare,
  Star,
  Settings 
} from 'lucide-react';
import { useAuthStore } from '@/stores/auth-store';
import { useOrganizationStatus } from '@/hooks/use-organizations';
import { MainLayout } from '@/components/layout/main-layout';
import { Spinner } from '@/components/ui/spinner';
import { Badge } from '@/components/ui/badge';
import { ROUTES } from '@/config';
import { cn } from '@/lib/utils';

interface DashboardLayoutProps {
  children: React.ReactNode;
}

interface NavigationItem {
  name: string;
  href: string;
  icon: React.ComponentType<any>;
  badge?: string | number;
  description?: string;
}

export function DashboardLayout({ children }: DashboardLayoutProps) {
  const { user, isAuthenticated, isLoading } = useAuthStore();
  const router = useRouter();
  const pathname = usePathname();
  const { hasOrganizations, hasPendingRequest, canSubmitRequest, isLoading: orgLoading } = useOrganizationStatus();

  useEffect(() => {
    if (!isLoading && !isAuthenticated) {
      router.push('/auth/login');
    }
  }, [isAuthenticated, isLoading, router]);

  if (isLoading) {
    return (
      <MainLayout>
        <div className="flex min-h-96 items-center justify-center">
          <Spinner size="lg" />
        </div>
      </MainLayout>
    );
  }

  if (!isAuthenticated) {
    return null;
  }

  const navigationItems: NavigationItem[] = [
    {
      name: 'Dashboard',
      href: ROUTES.DASHBOARD,
      icon: Home,
      description: 'Overview and quick actions'
    },
    {
      name: 'My Ads',
      href: ROUTES.USER_ADS,
      icon: FileText,
      description: 'Manage your advertisements'
    },
    {
      name: 'Create Ad',
      href: ROUTES.CREATE_AD,
      icon: Plus,
      description: 'Post a new advertisement'
    },
    {
      name: 'Messages',
      href: '/dashboard/messages',
      icon: MessageSquare,
      description: 'Chat with buyers and sellers'
    },
    {
      name: 'Favorites',
      href: '/dashboard/favorites',
      icon: Star,
      description: 'Your saved advertisements'
    },
    {
      name: 'Profile',
      href: ROUTES.PROFILE,
      icon: User,
      description: 'Account settings and information'
    }
  ];

  // Add organization-related navigation items
  if (!orgLoading) {
    if (hasOrganizations) {
      navigationItems.splice(-1, 0, {
        name: 'Organization',
        href: ROUTES.ORGANIZATION_MANAGEMENT,
        icon: Building2,
        description: 'Manage your organization'
      });
    } else if (hasPendingRequest) {
      navigationItems.splice(-1, 0, {
        name: 'Organization Request',
        href: ROUTES.BECOME_ORGANIZATION,
        icon: Building2,
        badge: 'Pending',
        description: 'Your organization request status'
      });
    } else if (canSubmitRequest) {
      navigationItems.splice(-1, 0, {
        name: 'Become Organization',
        href: ROUTES.BECOME_ORGANIZATION,
        icon: Building2,
        description: 'Submit organization request'
      });
    }
  }

  return (
    <MainLayout>
      <div className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
        <div className="flex flex-col lg:flex-row gap-8">
          {/* Sidebar Navigation */}
          <div className="w-full lg:w-64 flex-shrink-0">
            <div className="bg-white rounded-lg border border-gray-200 p-4">
              <div className="mb-6">
                <h2 className="text-lg font-semibold text-gray-900 mb-1">
                  Welcome back, {user?.firstName}!
                </h2>
                <p className="text-sm text-gray-600">
                  Manage your account and ads
                </p>
              </div>
              
              <nav className="space-y-1">
                {navigationItems.map((item) => {
                  const isActive = pathname === item.href;
                  const Icon = item.icon;
                  
                  return (
                    <Link
                      key={item.name}
                      href={item.href}
                      className={cn(
                        'flex items-center px-3 py-2 text-sm font-medium rounded-md transition-colors',
                        isActive
                          ? 'bg-blue-50 text-blue-700 border-blue-200'
                          : 'text-gray-700 hover:text-gray-900 hover:bg-gray-50'
                      )}
                    >
                      <Icon className="mr-3 h-4 w-4 flex-shrink-0" />
                      <span className="flex-1">{item.name}</span>
                      {item.badge && (
                        <Badge 
                          variant={item.badge === 'Pending' ? 'secondary' : 'default'}
                          className="ml-2 text-xs"
                        >
                          {item.badge}
                        </Badge>
                      )}
                    </Link>
                  );
                })}
              </nav>

              {/* Organization Status */}
              {!orgLoading && (
                <div className="mt-6 pt-6 border-t border-gray-200">
                  <div className="text-xs font-medium text-gray-500 uppercase tracking-wider mb-3">
                    Organization Status
                  </div>
                  {hasOrganizations ? (
                    <div className="flex items-center text-sm text-green-600">
                      <Users className="w-4 h-4 mr-2" />
                      <span>Organization Member</span>
                    </div>
                  ) : hasPendingRequest ? (
                    <div className="flex items-center text-sm text-yellow-600">
                      <Building2 className="w-4 h-4 mr-2" />
                      <span>Request Pending</span>
                    </div>
                  ) : (
                    <div className="flex items-center text-sm text-gray-500">
                      <Building2 className="w-4 h-4 mr-2" />
                      <span>Individual Account</span>
                    </div>
                  )}
                </div>
              )}
            </div>
          </div>

          {/* Main Content */}
          <div className="flex-1 min-w-0">
            {children}
          </div>
        </div>
      </div>
    </MainLayout>
  );
}