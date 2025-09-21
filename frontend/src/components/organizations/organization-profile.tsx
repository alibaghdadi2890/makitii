'use client';

import { useState } from 'react';
import { 
  Building2, 
  MapPin, 
  Phone, 
  Mail, 
  Globe, 
  Calendar,
  Shield,
  Users,
  MessageSquare
} from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Card } from '@/components/ui/card';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { useOrganization, useOrganizationAds, useOrganizationMembers } from '@/hooks/use-organizations';
import { useOrganizationStatus } from '@/hooks/use-organizations';
import { getImageUrl } from '@/utils/image';
import type { Organization } from '@/types';

interface OrganizationProfileProps {
  organizationId: string;
}

export function OrganizationProfile({ organizationId }: OrganizationProfileProps) {
  const { data: organization, isLoading: orgLoading } = useOrganization(organizationId);
  const { data: organizationAds, isLoading: adsLoading } = useOrganizationAds(organizationId);
  const { data: members, isLoading: membersLoading } = useOrganizationMembers(organizationId);
  const { hasOrganizations } = useOrganizationStatus();

  if (orgLoading) {
    return (
      <div className="max-w-6xl mx-auto p-6">
        <div className="animate-pulse">
          <div className="h-64 bg-gray-200 rounded-lg mb-6"></div>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div className="md:col-span-2 space-y-4">
              <div className="h-8 bg-gray-200 rounded"></div>
              <div className="h-32 bg-gray-200 rounded"></div>
            </div>
            <div className="space-y-4">
              <div className="h-8 bg-gray-200 rounded"></div>
              <div className="h-64 bg-gray-200 rounded"></div>
            </div>
          </div>
        </div>
      </div>
    );
  }

  if (!organization) {
    return (
      <div className="max-w-6xl mx-auto p-6 text-center">
        <div className="py-12">
          <Building2 className="w-16 h-16 text-gray-400 mx-auto mb-4" />
          <h1 className="text-2xl font-bold text-gray-900 mb-2">Organization Not Found</h1>
          <p className="text-gray-600">
            The organization you're looking for doesn't exist or has been removed.
          </p>
        </div>
      </div>
    );
  }

  const isUserMember = hasOrganizations; // Simplified check - could be enhanced

  return (
    <div className="max-w-6xl mx-auto p-6">
      {/* Header Section */}
      <Card className="p-6 mb-6">
        <div className="flex flex-col md:flex-row items-start md:items-center space-y-4 md:space-y-0 md:space-x-6">
          {/* Organization Logo */}
          <div className="flex-shrink-0">
            <div className="w-24 h-24 md:w-32 md:h-32">
              {organization.logoUrl ? (
                <img
                  src={getImageUrl(organization.logoUrl) || organization.logoUrl}
                  alt={`${organization.name} logo`}
                  className="w-full h-full object-contain rounded-lg border"
                />
              ) : (
                <div className="w-full h-full bg-gray-100 rounded-lg flex items-center justify-center border">
                  <Building2 className="w-8 h-8 md:w-12 md:h-12 text-gray-400" />
                </div>
              )}
            </div>
          </div>

          {/* Organization Info */}
          <div className="flex-grow">
            <div className="flex items-center space-x-2 mb-2">
              <h1 className="text-2xl md:text-3xl font-bold text-gray-900">
                {organization.name}
              </h1>
              {organization.isActive && (
                <Shield className="w-6 h-6 text-blue-500" title="Verified Organization" />
              )}
            </div>

            <p className="text-gray-600 mb-4 max-w-2xl">{organization.description}</p>

            {/* Quick Info */}
            <div className="flex flex-wrap gap-4 text-sm text-gray-600">
              {(organization.city || organization.country) && (
                <div className="flex items-center space-x-1">
                  <MapPin className="w-4 h-4" />
                  <span>{[organization.city, organization.country].filter(Boolean).join(', ')}</span>
                </div>
              )}
              <div className="flex items-center space-x-1">
                <Users className="w-4 h-4" />
                <span>{members?.length || 0} members</span>
              </div>
              <div className="flex items-center space-x-1">
                <Calendar className="w-4 h-4" />
                <span>Since {new Date(organization.createdAt).getFullYear()}</span>
              </div>
            </div>
          </div>

          {/* Actions */}
          <div className="flex flex-col space-y-2">
            {organization.website && (
              <Button variant="outline" asChild>
                <a 
                  href={organization.website} 
                  target="_blank" 
                  rel="noopener noreferrer"
                  className="flex items-center space-x-2"
                >
                  <Globe className="w-4 h-4" />
                  <span>Visit Website</span>
                </a>
              </Button>
            )}
            <Button variant="outline" className="flex items-center space-x-2">
              <MessageSquare className="w-4 h-4" />
              <span>Contact</span>
            </Button>
          </div>
        </div>
      </Card>

      {/* Tabs Section */}
      <Tabs defaultValue="ads" className="space-y-6">
        <TabsList className="grid w-full grid-cols-3 lg:w-auto lg:inline-grid">
          <TabsTrigger value="ads">
            Ads ({organizationAds?.totalCount || 0})
          </TabsTrigger>
          <TabsTrigger value="about">About</TabsTrigger>
          {isUserMember && (
            <TabsTrigger value="members">
              Members ({members?.length || 0})
            </TabsTrigger>
          )}
        </TabsList>

        {/* Ads Tab */}
        <TabsContent value="ads" className="space-y-6">
          {adsLoading ? (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
              {[...Array(6)].map((_, i) => (
                <div key={i} className="animate-pulse">
                  <div className="h-48 bg-gray-200 rounded-lg mb-4"></div>
                  <div className="h-4 bg-gray-200 rounded mb-2"></div>
                  <div className="h-4 bg-gray-200 rounded w-3/4"></div>
                </div>
              ))}
            </div>
          ) : organizationAds && organizationAds.data.length > 0 ? (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
              {organizationAds.data.map((ad) => (
                <Card key={ad.id} className="overflow-hidden hover:shadow-lg transition-shadow">
                  {ad.images.length > 0 && (
                    <div className="h-48 overflow-hidden">
                      <img
                        src={ad.images[0].thumbnailUrl || ad.images[0].imageUrl}
                        alt={ad.title}
                        className="w-full h-full object-cover"
                      />
                    </div>
                  )}
                  <div className="p-4">
                    <h3 className="font-semibold text-gray-900 mb-2 line-clamp-2">
                      {ad.title}
                    </h3>
                    {ad.price && (
                      <p className="text-lg font-bold text-blue-600 mb-2">
                        {ad.currency || '$'}{ad.price.toLocaleString()}
                      </p>
                    )}
                    <p className="text-sm text-gray-600 line-clamp-2 mb-3">
                      {ad.description}
                    </p>
                    <div className="flex items-center justify-between text-xs text-gray-500">
                      <span>{ad.location || ad.city}</span>
                      <span>{new Date(ad.createdAt).toLocaleDateString()}</span>
                    </div>
                  </div>
                </Card>
              ))}
            </div>
          ) : (
            <div className="text-center py-12">
              <Building2 className="w-16 h-16 text-gray-400 mx-auto mb-4" />
              <h3 className="text-lg font-semibold text-gray-900 mb-2">No Ads Yet</h3>
              <p className="text-gray-600">
                This organization hasn't posted any ads yet.
              </p>
            </div>
          )}
        </TabsContent>

        {/* About Tab */}
        <TabsContent value="about" className="space-y-6">
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Organization Details</h3>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <div className="space-y-4">
                <div>
                  <label className="text-sm font-medium text-gray-700 block mb-1">
                    Contact Phone
                  </label>
                  <div className="flex items-center space-x-2 text-gray-900">
                    <Phone className="w-4 h-4 text-gray-400" />
                    <span>{organization.contactPhone}</span>
                  </div>
                </div>

                {organization.contactEmail && (
                  <div>
                    <label className="text-sm font-medium text-gray-700 block mb-1">
                      Contact Email
                    </label>
                    <div className="flex items-center space-x-2 text-gray-900">
                      <Mail className="w-4 h-4 text-gray-400" />
                      <span>{organization.contactEmail}</span>
                    </div>
                  </div>
                )}

                {organization.website && (
                  <div>
                    <label className="text-sm font-medium text-gray-700 block mb-1">
                      Website
                    </label>
                    <div className="flex items-center space-x-2 text-blue-600">
                      <Globe className="w-4 h-4 text-gray-400" />
                      <a 
                        href={organization.website} 
                        target="_blank" 
                        rel="noopener noreferrer"
                        className="hover:underline"
                      >
                        {organization.website.replace(/https?:\/\//, '')}
                      </a>
                    </div>
                  </div>
                )}
              </div>

              <div className="space-y-4">
                {organization.address && (
                  <div>
                    <label className="text-sm font-medium text-gray-700 block mb-1">
                      Address
                    </label>
                    <p className="text-gray-900">{organization.address}</p>
                  </div>
                )}

                <div>
                  <label className="text-sm font-medium text-gray-700 block mb-1">
                    Status
                  </label>
                  <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${
                    organization.status === 'Active' 
                      ? 'bg-green-100 text-green-800' 
                      : 'bg-yellow-100 text-yellow-800'
                  }`}>
                    {organization.status}
                  </span>
                </div>

                <div>
                  <label className="text-sm font-medium text-gray-700 block mb-1">
                    Member Since
                  </label>
                  <p className="text-gray-900">
                    {new Date(organization.createdAt).toLocaleDateString('en-US', {
                      year: 'numeric',
                      month: 'long',
                      day: 'numeric'
                    })}
                  </p>
                </div>
              </div>
            </div>
          </Card>
        </TabsContent>

        {/* Members Tab (only for organization members) */}
        {isUserMember && (
          <TabsContent value="members" className="space-y-6">
            <Card className="p-6">
              <h3 className="text-lg font-semibold text-gray-900 mb-4">Organization Members</h3>
              {membersLoading ? (
                <div className="space-y-4">
                  {[...Array(3)].map((_, i) => (
                    <div key={i} className="animate-pulse flex items-center space-x-4">
                      <div className="w-12 h-12 bg-gray-200 rounded-full"></div>
                      <div className="flex-grow">
                        <div className="h-4 bg-gray-200 rounded mb-2"></div>
                        <div className="h-3 bg-gray-200 rounded w-1/2"></div>
                      </div>
                    </div>
                  ))}
                </div>
              ) : members && members.length > 0 ? (
                <div className="space-y-4">
                  {members.map((member) => (
                    <div key={member.id} className="flex items-center space-x-4 p-4 border rounded-lg">
                      <div className="w-12 h-12 bg-gray-100 rounded-full flex items-center justify-center">
                        {member.user?.profileImageUrl ? (
                          <img
                            src={member.user.profileImageUrl}
                            alt={member.user.fullName}
                            className="w-full h-full rounded-full object-cover"
                          />
                        ) : (
                          <span className="text-lg font-semibold text-gray-600">
                            {member.user?.fullName.charAt(0) || '?'}
                          </span>
                        )}
                      </div>
                      <div className="flex-grow">
                        <h4 className="font-semibold text-gray-900">
                          {member.user?.fullName || 'Unknown User'}
                        </h4>
                        <p className="text-sm text-gray-600">
                          {member.role} • Joined {new Date(member.joinedAt).toLocaleDateString()}
                        </p>
                        {member.user?.city && (
                          <p className="text-xs text-gray-500">
                            {member.user.city}
                          </p>
                        )}
                      </div>
                      <span className={`px-2 py-1 text-xs rounded-full font-medium ${
                        member.role === 'Owner' 
                          ? 'bg-purple-100 text-purple-800'
                          : member.role === 'Admin'
                          ? 'bg-blue-100 text-blue-800'
                          : 'bg-gray-100 text-gray-800'
                      }`}>
                        {member.role}
                      </span>
                    </div>
                  ))}
                </div>
              ) : (
                <div className="text-center py-8">
                  <Users className="w-12 h-12 text-gray-400 mx-auto mb-4" />
                  <p className="text-gray-600">No members to display.</p>
                </div>
              )}
            </Card>
          </TabsContent>
        )}
      </Tabs>
    </div>
  );
}