'use client';

import Link from 'next/link';
import { Building2, ExternalLink, MapPin, Shield } from 'lucide-react';
import { getImageUrl } from '@/utils/image';
import type { Ad } from '@/types';

interface OrganizationBadgeProps {
  organization: NonNullable<Ad['organization']>;
  size?: 'sm' | 'md' | 'lg';
  showDetails?: boolean;
}

export function OrganizationBadge({ 
  organization, 
  size = 'md',
  showDetails = true 
}: OrganizationBadgeProps) {
  const sizeClasses = {
    sm: 'p-2 text-xs',
    md: 'p-3 text-sm',
    lg: 'p-4 text-base',
  };

  const logoSizeClasses = {
    sm: 'w-6 h-6',
    md: 'w-8 h-8',
    lg: 'w-10 h-10',
  };

  return (
    <Link 
      href={`/organizations/${organization.id}`}
      className={`
        inline-flex items-start space-x-3 bg-blue-50 hover:bg-blue-100 
        border border-blue-200 rounded-lg transition-colors
        ${sizeClasses[size]}
      `}
    >
      {/* Organization Logo */}
      <div className={`flex-shrink-0 ${logoSizeClasses[size]}`}>
        {organization.logoUrl ? (
          <img
            src={getImageUrl(organization.logoUrl) || organization.logoUrl}
            alt={`${organization.name} logo`}
            className="w-full h-full object-contain rounded"
          />
        ) : (
          <div className="w-full h-full bg-blue-100 rounded flex items-center justify-center">
            <Building2 className="w-1/2 h-1/2 text-blue-500" />
          </div>
        )}
      </div>

      {/* Organization Info */}
      <div className="flex-grow min-w-0">
        <div className="flex items-center space-x-1">
          <h4 className="font-semibold text-gray-900 truncate">
            {organization.name}
          </h4>
          {organization.isVerified && (
            <Shield className="w-4 h-4 text-blue-500 flex-shrink-0" title="Verified Organization" />
          )}
          <ExternalLink className="w-3 h-3 text-gray-400 flex-shrink-0" />
        </div>
        
        {showDetails && (
          <div className="mt-1 space-y-1">
            {(organization.city || organization.country) && (
              <div className="flex items-center space-x-1 text-gray-600">
                <MapPin className="w-3 h-3 flex-shrink-0" />
                <span className="text-xs truncate">
                  {[organization.city, organization.country].filter(Boolean).join(', ')}
                </span>
              </div>
            )}
            
            {organization.website && (
              <div className="text-xs text-blue-600 hover:text-blue-800 truncate">
                {organization.website.replace(/https?:\/\//, '')}
              </div>
            )}
          </div>
        )}
      </div>
    </Link>
  );
}