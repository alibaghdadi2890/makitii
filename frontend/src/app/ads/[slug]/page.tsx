'use client';

import { useState, useEffect } from 'react';
import { useParams } from 'next/navigation';
import Image from 'next/image';
import { MainLayout } from '@/components/layout/main-layout';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { getImageUrl } from '@/utils/image';
import { Button } from '@/components/ui/button';
import { Spinner } from '@/components/ui/spinner';
import { Alert, AlertDescription } from '@/components/ui/alert';
import { useAdBySlug } from '@/hooks/use-ads';
import { useAutoTrackView } from '@/hooks/use-track-view';
import { NewConversationForm } from '@/components/messages/new-conversation-form';
import { OrganizationBadge } from '@/components/ads/organization-badge';
import { PhotoViewer } from '@/components/ads/photo-viewer';
import { useAuthStore } from '@/stores/auth-store';
import { useSessionStore } from '@/stores/session-store';
import { formatCurrency, formatDate } from '@/utils/format';

export default function AdDetailsPage() {
  const params = useParams();
  const slug = params.slug as string;
  const { user, isAuthenticated } = useAuthStore();
  const sessionStore = useSessionStore();
  const [showMessageForm, setShowMessageForm] = useState(false);
  
  const { data: ad, isLoading, error } = useAdBySlug(slug);
  const { trackViewOnce } = useAutoTrackView(ad?.id);

  // Initialize session and track page view when ad is loaded
  useEffect(() => {
    if (ad?.id && ad.status === 'Approved') {
      // Update session with current page info only once
      const currentUrl = window.location.href;
      sessionStore.setPageUrl(currentUrl);
      sessionStore.updateActivity();
      
      // Track the view (with debouncing and deduplication)
      trackViewOnce();
    }
  }, [ad?.id, ad?.status]); // Remove sessionStore and trackViewOnce from dependencies

  if (isLoading) {
    return (
      <MainLayout>
        <div className="py-8">
          <div className="mx-auto max-w-4xl px-4 sm:px-6 lg:px-8">
            <div className="flex justify-center items-center py-12">
              <Spinner size="lg" />
            </div>
          </div>
        </div>
      </MainLayout>
    );
  }

  if (error || !ad) {
    return (
      <MainLayout>
        <div className="py-8">
          <div className="mx-auto max-w-4xl px-4 sm:px-6 lg:px-8">
            <Alert variant="destructive">
              <AlertDescription>
                {error?.message || 'Ad not found'}
              </AlertDescription>
            </Alert>
          </div>
        </div>
      </MainLayout>
    );
  }

  return (
    <MainLayout>
      <div className="py-8">
        <div className="mx-auto max-w-4xl px-4 sm:px-6 lg:px-8">
          <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
            {/* Main Content */}
            <div className="lg:col-span-2">
              {/* Photo Viewer */}
              {ad.images && ad.images.length > 0 ? (
                <PhotoViewer images={ad.images} className="mb-6" />
              ) : (
                <div className="aspect-[4/3] bg-gray-200 rounded-lg flex items-center justify-center mb-6">
                  <span className="text-gray-500">No images available</span>
                </div>
              )}

              {/* Title and Description */}
              <div className="mb-6">
                <h1 className="text-3xl font-bold text-gray-900 mb-4">
                  {ad.title}
                </h1>
                
                {ad.price && (
                  <div className="text-2xl font-bold text-blue-600 mb-4">
                    {formatCurrency(ad.price, ad.currency)}
                  </div>
                )}

                {/* Organization Badge
                {ad.organization && (
                  <div className="mb-4">
                    <OrganizationBadge organization={ad.organization} size="lg" />
                  </div>
                )}   */}

                <div className="prose max-w-none">
                  <p className="text-gray-700 whitespace-pre-wrap">
                    {ad.description}
                  </p>
                </div>
              </div>

              {/* Properties */}
              {ad.properties && ad.properties.length > 0 && (
                <Card className="mb-6">
                  <CardHeader>
                    <CardTitle>Details</CardTitle>
                  </CardHeader>
                  <CardContent>
                    <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                      {ad.properties.map((property) => (
                        <div key={property.id} className="flex justify-between">
                          <span className="font-medium text-gray-700">
                            {property.displayName}:
                          </span>
                          <span className="text-gray-900">
                            {property.value}
                          </span>
                        </div>
                      ))}
                    </div>
                  </CardContent>
                </Card>
              )}
            </div>

            {/* Sidebar */}
            <div className="lg:col-span-1">
              {/* Contact Card */}
              <Card className="mb-6">
                <CardHeader>
                  <CardTitle>
                    Contact {ad.organization ? 'Organization' : 'Seller'}
                  </CardTitle>
                </CardHeader>
                <CardContent>
                  <div className="space-y-4">
                    {ad.organization ? (
                      <div>
                        {/* Organization Logo and Name */}
                        <div className="flex items-center space-x-3 mb-3">
                          {ad.organization.logoUrl ? (
                            <div className="w-12 h-12 flex-shrink-0">
                              <Image
                                src={getImageUrl(ad.organization.logoUrl)}
                                alt={`${ad.organization.name} logo`}
                                width={48}
                                height={48}
                                className="w-full h-full object-contain rounded border"
                              />
                            </div>
                          ) : (
                            <div className="w-12 h-12 bg-gray-100 rounded border flex items-center justify-center flex-shrink-0">
                              <span className="text-gray-400 text-xs font-medium">
                                {ad.organization.name.charAt(0).toUpperCase()}
                              </span>
                            </div>
                          )}
                          <div>
                            <div className="font-medium text-gray-900">
                              {ad.organization.name}
                            </div>
                            {ad.organization.isVerified && (
                              <div className="text-xs text-blue-600 flex items-center">
                                ✓ Verified Organization
                              </div>
                            )}
                          </div>
                        </div>
                        
                        {/* Organization Location */}
                        {(ad.organization.city || ad.organization.country) && (
                          <div className="text-sm text-gray-500 mb-2">
                            📍 {[ad.organization.city, ad.organization.country].filter(Boolean).join(', ')}
                          </div>
                        )}
                        
                        {/* Organization Website */}
                        {ad.organization.website && (
                          <div className="text-sm text-blue-600 mb-2">
                            <a 
                              href={ad.organization.website} 
                              target="_blank" 
                              rel="noopener noreferrer"
                              className="hover:underline"
                            >
                              🌐 {ad.organization.website.replace(/https?:\/\//, '')}
                            </a>
                          </div>
                        )}
                      </div>
                    ) : (
                      <div>
                        <div className="font-medium text-gray-900">
                          {ad.user.fullName}
                        </div>
                        {(ad.user.city || ad.user.country) && (
                          <div className="text-sm text-gray-500">
                            {[ad.user.city, ad.user.country].filter(Boolean).join(', ')}
                          </div>
                        )}
                      </div>
                    )}

                    {/* Phone Contact Button - Use organization phone if available, fallback to ad contact phone */}
                    {(ad.organization?.contactPhone || ad.contactPhone) && (
                      <Button variant="primary" className="w-full">
                        📞 Call {ad.organization?.contactPhone || ad.contactPhone}
                      </Button>
                    )}

                    {/* Message Button */}
                    {isAuthenticated && user?.id !== ad.user.id && (
                      <Button 
                        variant="outline" 
                        className="w-full"
                        onClick={() => setShowMessageForm(true)}
                      >
                        Send Message
                      </Button>
                    )}

                  </div>
                </CardContent>
              </Card>

              {/* Ad Info */}
              <Card>
                <CardHeader>
                  <CardTitle>Ad Information</CardTitle>
                </CardHeader>
                <CardContent>
                  <div className="space-y-3 text-sm">
                    <div className="flex justify-between">
                      <span className="text-gray-600">Category:</span>
                      <span className="font-medium">{ad.categoryName}</span>
                    </div>
                    <div className="flex justify-between">
                      <span className="text-gray-600">Posted:</span>
                      <span className="font-medium">{formatDate(ad.createdAt)}</span>
                    </div>
                    <div className="flex justify-between">
                      <span className="text-gray-600">Views:</span>
                      <span className="font-medium">{ad.viewsCount}</span>
                    </div>
                    <div className="flex justify-between">
                      <span className="text-gray-600">Status:</span>
                      <span className={`font-medium ${
                        ad.status === 'Approved' ? 'text-green-600' : 
                        ad.status === 'PendingApproval' ? 'text-yellow-600' : 
                        'text-gray-600'
                      }`}>
                        {ad.status}
                      </span>
                    </div>
                  </div>
                </CardContent>
              </Card>
            </div>
          </div>

          {/* Message Form */}
          {showMessageForm && (
            <div className="mt-8">
              <NewConversationForm
                recipientId={ad.user.id}
                recipientName={ad.user.fullName}
                adId={ad.id}
                adTitle={ad.title}
                onSuccess={() => {
                  setShowMessageForm(false);
                  // Optionally redirect to messages page
                }}
                onCancel={() => setShowMessageForm(false)}
              />
            </div>
          )}

        </div>
      </div>
    </MainLayout>
  );
}